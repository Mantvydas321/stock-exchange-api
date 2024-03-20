using MediatR;

namespace StockExchange.API.Application.Commands;

public class DepositFundsCommand : IRequest
{
    public decimal Balance { get; set; }
}
