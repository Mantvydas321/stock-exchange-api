using MediatR;

namespace stock_exchange_api.Application.Commands;

public class WithdrawMoneyCommand : IRequest
{
    public decimal Balance { get; set; }
}
