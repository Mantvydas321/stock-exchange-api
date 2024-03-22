using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;
using System.Data;

namespace StockExchange.API.Application.Queries;


public class OrderQueryHandler : IRequestHandler<OrderQuery, OrderData>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _user;

    public OrderQueryHandler(DatabaseContext database, IUserService user)
    {
        _database = database;
        _user = user;
    }

    // TODO return OrderData
    public async Task<OrderData> Handle(OrderQuery request, CancellationToken cancellationToken)
    {
        var user = _user.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }
        var entity = await _database.Orders.FirstOrDefaultAsync(p => p.Id == request.OrderId, cancellationToken: cancellationToken);
        if (entity == null)
        {
            throw new OrderNotFoundException(request.OrderId);
        }

        if (user.Id != entity.UserId)
        {
            throw new OrderIsNotYoursException(request.OrderId);
        }

        return new OrderData
        {
            Id = entity.Id,
            Ticker = entity.Ticker,
            Price = entity.Price,
            VolumeRemaining = entity.VolumeRemaining,
            VolumeRequested = entity.VolumeRequested,
            Expiration = entity.Expiration,
            OrderType = entity.OrderType,
            ModifiedDate = entity.ModifiedDate,
            CreatedDate = entity.CreatedDate,
            Status = entity.Status
        };
    }
}
