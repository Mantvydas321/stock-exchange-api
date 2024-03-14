using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using MediatR;
using stock_exchange_api.Database;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace stock_exchange_api.Application.Queries;

public class OrderBooksQuery : IRequest<List<ActiveOrderEntity>>
{
    [BindNever]
    public string? Ticker { get; set; }


    [DefaultValue(1)]
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [DefaultValue(10)]
    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}
