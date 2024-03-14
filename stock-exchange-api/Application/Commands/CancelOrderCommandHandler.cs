using MediatR;
using Microsoft.EntityFrameworkCore;
using stock_exchange_api.Application.Data;
using stock_exchange_api.Application.Exceptions;
using stock_exchange_api.Database;
using stock_exchange_api.Services;
using System.Data;

namespace stock_exchange_api.Application.Commands;

public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _userService;

    public CancelOrderCommandHandler(DatabaseContext database, IUserService userService)
    {
        _database = database;
        _userService = userService;
    }

    public async Task Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }

        var entity = await _database.ActiveOrders.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken: cancellationToken);

        if(entity == null)
        {
            throw new Exception("Order was not found.");
        }

        if(entity.Status == OrderStatus.Filled)
        {
            throw new Exception("Order is filled");
        }

        if(entity.Status == OrderStatus.PartiallyFilled)
        {
            throw new Exception("Order is partially filled");
        }

        if(entity.Status == OrderStatus.Unfilled)
        {
            entity.Status = OrderStatus.Cancelled;
        }

        if(user.Id != entity.UserId)
        {
            throw new OrderIsNotYoursException(entity.Id);
        }
        await _database.SaveChangesAsync(cancellationToken);
    }
}
