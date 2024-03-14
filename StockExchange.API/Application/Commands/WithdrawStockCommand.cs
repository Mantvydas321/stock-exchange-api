using MediatR;

namespace StockExchange.API.Application.Commands;

public class WithdrawStockCommand : IRequest
{
    public string Ticker { get; set; }
    public int Count { get; set; }
}
