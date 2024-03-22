using MediatR;
using StockExchange.API.Application.Data;

namespace StockExchange.API.Application.Queries;

public class OrderQuery : IRequest<OrderData>
{
    public Guid OrderId { get; set; }
}
