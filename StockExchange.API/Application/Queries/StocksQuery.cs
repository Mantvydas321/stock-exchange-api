using MediatR;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace StockExchange.API.Application.Queries;

public class StocksQuery : IRequest<List<StockEntity>>
{
    [DefaultValue(1)]
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [DefaultValue(10)]
    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}
