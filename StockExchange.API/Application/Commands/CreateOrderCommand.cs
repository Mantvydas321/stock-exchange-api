using MediatR;
using StockExchange.API.Application.Data;

namespace StockExchange.API.Application.Commands;

public class CreateOrderCommand : IRequest<Guid>
{
    public OrderType OrderType { get; set; }
    public int Volume { get; set; }
    public decimal Price { get; set; }
    public DateTime Expiration { get; set; }
    public string Ticker { get; set; }
}
