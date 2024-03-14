using MediatR;
using stock_exchange_api.Application.Data;

namespace stock_exchange_api.Application.Commands;

public class CreateOrderCommand : IRequest
{
    public OrderType OrderType { get; set; }
    public int Volume { get; set; }
    public decimal Price { get; set; }
    public DateTime Expiration { get; set; }
    public string Ticker { get; set; }
}
