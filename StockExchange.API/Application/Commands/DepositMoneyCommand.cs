using MediatR;

namespace StockExchange.API.Application.Commands;

public class DepositMoneyCommand : IRequest
{
    public decimal Balance { get; set; }
}
