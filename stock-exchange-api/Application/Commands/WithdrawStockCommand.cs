using MediatR;

namespace stock_exchange_api.Application.Commands;

public class WithdrawStockCommand : IRequest
{
    public string Ticker { get; set; }
    public int Count { get; set; }
}
