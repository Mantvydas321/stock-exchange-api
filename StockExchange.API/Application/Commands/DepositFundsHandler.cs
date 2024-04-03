using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;

namespace StockExchange.API.Application.Commands;

public class DepositFundsHandler : IRequestHandler<DepositFundsCommand>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _userService;

    public DepositFundsHandler(DatabaseContext database, IUserService userService)
    {
        _database = database;
        _userService = userService;
    }

    public async Task Handle(DepositFundsCommand request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }

        var existingUser = await _database.Users
            .FirstAsync(s => s.Id == user.Id, cancellationToken);
        
        if (request.Balance >= 0.01m)
        {
            existingUser.Balance += request.Balance;
        }
        else
        {
            throw new WrongFundDepositAmountException();
        }

        var transactionId = Guid.NewGuid();
		var entity = new BalanceTransactionEntity
		{
            Id = transactionId,
		    Type = TransactionType.Deposit,
            Amount = request.Balance,
            CreatedDate = DateTime.UtcNow,
		};
		_database.BalanceTransactions.Add(entity);

		await _database.SaveChangesAsync(cancellationToken);
    }
}