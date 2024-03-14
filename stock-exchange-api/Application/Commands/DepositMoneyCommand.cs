using MediatR;

namespace stock_exchange_api.Application.Commands;

public class DepositMoneyCommand : IRequest
{
    public decimal Balance { get; set; }
}
