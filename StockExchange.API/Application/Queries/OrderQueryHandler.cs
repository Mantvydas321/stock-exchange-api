using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using System.Data;

namespace StockExchange.API.Application.Queries;

public class OrderQueryHandler : IRequestHandler<OrderQuery, ActiveOrderEntity>
{
    private readonly DatabaseContext _database;

    public OrderQueryHandler(DatabaseContext database)
    {
        _database = database;
    }

    public async Task<ActiveOrderEntity> Handle(OrderQuery request, CancellationToken cancellationToken)
    {
        return await _database.ActiveOrders.FirstOrDefaultAsync(p => p.Id == request.OrderId, cancellationToken: cancellationToken)
       ??    throw new OrderNotFoundException(request.OrderId);
    }
}
