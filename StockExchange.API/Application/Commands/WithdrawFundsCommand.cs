using MediatR;

namespace StockExchange.API.Application.Commands;

public class WithdrawFundsCommand : IRequest
{
    public decimal Balance { get; set; }
}
