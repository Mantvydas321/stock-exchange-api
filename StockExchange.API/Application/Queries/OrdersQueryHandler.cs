using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;

namespace StockExchange.API.Application.Queries;

public class OrdersQueryHandler : IRequestHandler<OrdersQuery, List<ActiveOrderEntity>>
{
    private readonly DatabaseContext _database;

    public OrdersQueryHandler(DatabaseContext database)
    {
        _database = database;
    }

    public async Task<List<ActiveOrderEntity>> Handle(OrdersQuery request, CancellationToken cancellationToken)
    {
        return await _database.ActiveOrders
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);
    }
}
