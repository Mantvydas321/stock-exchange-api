using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json.Serialization;

namespace StockExchange.API.Application.Commands;

public class UpdateOrderCommand : IRequest
{
    [JsonIgnore]
    public Guid OrderId { get; set; }
    public int? Volume { get; set; }
    public decimal? Price { get; set; }
    public DateTime? Expiration { get; set; }
}
