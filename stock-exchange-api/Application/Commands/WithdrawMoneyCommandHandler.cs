using MediatR;
using Microsoft.EntityFrameworkCore;
using stock_exchange_api.Application.Exceptions;
using stock_exchange_api.Database;
using stock_exchange_api.Services;

namespace stock_exchange_api.Application.Commands;

public class WithdrawMoneyCommandHandler : IRequestHandler<WithdrawMoneyCommand>
{
    public readonly DatabaseContext _database;
    public readonly IUserService _userService;

    public WithdrawMoneyCommandHandler(DatabaseContext database, IUserService userService)
    {
        _database = database;
        _userService = userService;
    }

    public async Task Handle(WithdrawMoneyCommand request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }

        var userId = await _database.Users.FirstOrDefaultAsync(s => s.Id == user.Id);

        if (userId.Balance < request.Balance)
        {
            throw new InsufficientStockQuantityException();
        }

        userId.Balance -= request.Balance;
        await _database.SaveChangesAsync(cancellationToken);
    }
}
