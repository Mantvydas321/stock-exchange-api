using MediatR;

namespace StockExchange.API.Application.Commands;

public class WithdrawMoneyCommand : IRequest
{
    public decimal Balance { get; set; }
}
