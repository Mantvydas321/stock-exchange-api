using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;

namespace StockExchange.API.Application.Commands;

public class WithdrawFundsCommandHandler : IRequestHandler<WithdrawFundsCommand>
{
    public readonly DatabaseContext _database;
    public readonly IUserService _userService;

    public WithdrawFundsCommandHandler(DatabaseContext database, IUserService userService)
    {
        _database = database;
        _userService = userService;
    }

    public async Task Handle(WithdrawFundsCommand request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }

        var userId = await _database.Users.FirstAsync(s => s.Id == user.Id, cancellationToken: cancellationToken);

        if (userId.Balance < request.Balance)
        {
            throw new InsuficientFundsException();
        }

        if(request.Balance >= 0.01m)
        {
			userId.Balance -= request.Balance;
        }
        else
        {
			throw new WrongFundWithdrawAmountException();
		}

		var transactionId = Guid.NewGuid();
		var entity = new BalanceTransactionEntity
		{
			Id = transactionId,
			Type = TransactionType.Withdraw,
			Amount = request.Balance,
			CreatedDate = DateTime.UtcNow,
		};
		_database.BalanceTransactions.Add(entity);

		await _database.SaveChangesAsync(cancellationToken);
    }
}
