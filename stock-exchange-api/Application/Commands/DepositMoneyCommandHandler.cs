using MediatR;
using Microsoft.EntityFrameworkCore;
using stock_exchange_api.Application.Exceptions;
using stock_exchange_api.Database;
using stock_exchange_api.Services;

namespace stock_exchange_api.Application.Commands;

public class DepositMoneyCommandHandler : IRequestHandler<DepositMoneyCommand>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _userService;

    public DepositMoneyCommandHandler(DatabaseContext database, IUserService userService)
    {
        _database = database;
        _userService = userService;
    }

    public async Task Handle(DepositMoneyCommand request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }
        var existingUser = await _database.Users
               .FirstOrDefaultAsync(s => s.Id == user.Id, cancellationToken);

        if (existingUser != null)
        {
            existingUser.Balance += request.Balance;
        }
        else
        {
            var entity = new UserEntity
            {
                Balance = request.Balance,
            };
            _database.Users.Add(entity);
        }

        await _database.SaveChangesAsync(cancellationToken);
    }
}
