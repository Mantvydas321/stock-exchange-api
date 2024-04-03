using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;

namespace StockExchange.API.Application.Commands;

public class DepositPortfolioCommandHandler : IRequestHandler<DepositPortfolioCommand>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _userService;

    public DepositPortfolioCommandHandler(DatabaseContext database, IUserService userService)
    {
        _database = database;
        _userService = userService;
    }

    public async Task Handle(DepositPortfolioCommand request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }
        var existingStock = await _database.StockInventory
               .FirstOrDefaultAsync(s => s.UserId == user.Id && s.Ticker == request.Ticker, cancellationToken);

        if (existingStock != null)
        {
            existingStock.Count += request.Count;
        }
        else
        {
            var entity = new StockInventoryEntity
            {
                Ticker = request.Ticker,
                Count = request.Count,
                UserId = user.Id,
            };
            _database.StockInventory.Add(entity);
        }
        if(request.Count <= 0)
        {
            throw new WrongPortfolioDepositAmountException();
        }

        var transactionId = Guid.NewGuid();
        var stockTransactionEntity = new StockTransactionEntity
        {
            Id = transactionId,
			Type = TransactionType.Deposit,
            Ticker = request.Ticker,
			Volume = request.Count,
			CreatedDate = DateTime.UtcNow,
		};
		_database.StockTransactions.Add(stockTransactionEntity);

		await _database.SaveChangesAsync(cancellationToken);
    }
}