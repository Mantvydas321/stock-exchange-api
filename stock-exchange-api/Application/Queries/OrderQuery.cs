using MediatR;
using stock_exchange_api.Database;

namespace stock_exchange_api.Application.Queries;

public class OrderQuery : IRequest<ActiveOrderEntity>
{
    public Guid OrderId { get; set; }
}
