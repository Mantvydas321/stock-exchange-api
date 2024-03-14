using MediatR;

namespace stock_exchange_api.Application.Commands;

public class CreateSellOrderCommand : IRequest
{
    public int Volume { get; set; }
    public decimal Price { get; set; }
    public DateTime Expiration { get; set; }
    public string Ticker { get; set; }
}
