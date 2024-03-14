using MediatR;

namespace StockExchange.API.Application.Commands;

public class DepositStockCommand : IRequest
{
    public string Ticker { get; set; }
    public int Count { get; set; }
}
