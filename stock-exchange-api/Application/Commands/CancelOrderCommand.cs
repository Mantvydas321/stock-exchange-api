using MediatR;

namespace stock_exchange_api.Application.Commands;

public class CancelOrderCommand : IRequest
{
    public Guid Id { get; set; }
}
