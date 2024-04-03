using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;

namespace StockExchange.API.Application.Commands;

public class WithdrawPortfolioCommandHandler : IRequestHandler<WithdrawPortfolioCommand>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _userService;

    public WithdrawPortfolioCommandHandler(DatabaseContext database, IUserService userService)
    {
        _database = database;
        _userService = userService;
    }

    public async Task Handle(WithdrawPortfolioCommand request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }

        var stockInventory = await _database.StockInventory.FirstOrDefaultAsync(p => p.Ticker == request.Ticker && p.UserId == user.Id, cancellationToken: cancellationToken);
        if (stockInventory == null)
        {
            throw new StockItemNotFoundException(request.Ticker);
        }

        if (stockInventory.Count < request.Count)
        {
            throw new InsufficientStockQuantityException();
        }

        if(request.Count <= 0)
        {
            throw new WrongPortfolioWithdrawAmountException();
        }

        // Withdraw the stock from the user's portfolio
        stockInventory.Count -= request.Count;

		var transactionId = Guid.NewGuid();
		var entity = new StockTransactionEntity
		{
			Id = transactionId,
			Type = TransactionType.Withdraw,
			Ticker = request.Ticker,
			Volume = request.Count,
			CreatedDate = DateTime.UtcNow,
		};
		_database.StockTransactions.Add(entity);

		await _database.SaveChangesAsync(cancellationToken);
    }
}

