using MediatR;

namespace StockExchange.API.Application.Commands;

public class CancelOrderCommand : IRequest
{
    public Guid Id { get; set; }
}
