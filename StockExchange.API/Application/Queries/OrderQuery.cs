using MediatR;
using StockExchange.API.Database;

namespace StockExchange.API.Application.Queries;

public class OrderQuery : IRequest<OrderEntity>
{
    public Guid OrderId { get; set; }
}
