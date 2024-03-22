using Azure.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;
using System.Threading;

namespace StockExchange.API.Application.Queries;

public class OrdersQueryHandler : IRequestHandler<OrdersQuery, List<OrderData>>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _user;

    public OrdersQueryHandler(DatabaseContext database, IUserService user)
    {
        _database = database;
        _user = user;
    }

    public async Task<List<OrderData>> Handle(OrdersQuery request, CancellationToken cancellationToken)
    {
        var user = _user.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }

        var orders = await _database.Orders
            .Where(p => p.UserId == user.Id)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        List<OrderData> result = new List<OrderData>();
        foreach (OrderEntity order in orders)
        {
            OrderData orderData = new OrderData()
            {
                Id = order.Id,
                VolumeRemaining = order.VolumeRemaining,
                VolumeRequested = order.VolumeRequested,
                Price = order.Price,
                Expiration = order.Expiration,
                Status = order.Status,
                CreatedDate = order.CreatedDate,
                Ticker = order.Ticker,
                ModifiedDate = order.ModifiedDate,
                OrderType = order.OrderType,
            };
            result.Add(orderData);
        }

        return result;
    }
}