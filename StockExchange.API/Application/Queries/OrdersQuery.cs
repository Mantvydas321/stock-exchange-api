using MediatR;
using StockExchange.API.Application.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using StockExchange.API.Database;

namespace StockExchange.API.Application.Queries;

public class OrdersQuery : IRequest<List<ActiveOrderEntity>>
{
    [DefaultValue(1)]
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [DefaultValue(10)]
    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}
