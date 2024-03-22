using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;

namespace StockExchange.API.Application.Queries;

public class OrderBooksQueryHandler : IRequestHandler<OrderBooksQuery, List<OrderData>>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _userService;

    public OrderBooksQueryHandler(DatabaseContext database, IUserService userService)
    {
        _database = database;
        _userService = userService;
    }
    public async Task<List<OrderData>> Handle(OrderBooksQuery request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }

        var orders = await _database.Orders
            .Where(p => p.Ticker == request.Ticker)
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
