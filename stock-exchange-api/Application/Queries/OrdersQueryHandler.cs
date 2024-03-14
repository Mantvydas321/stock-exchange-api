using MediatR;
using Microsoft.EntityFrameworkCore;
using stock_exchange_api.Application.Data;
using stock_exchange_api.Database;

namespace stock_exchange_api.Application.Queries;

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
