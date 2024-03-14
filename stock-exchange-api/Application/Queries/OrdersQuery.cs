using MediatR;
using stock_exchange_api.Application.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using stock_exchange_api.Database;

namespace stock_exchange_api.Application.Queries;

public class OrdersQuery : IRequest<List<ActiveOrderEntity>>
{
    [DefaultValue(1)]
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [DefaultValue(10)]
    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}
