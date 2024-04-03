using MediatR;
using StockExchange.API.Application.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace StockExchange.API.Application.Commands;

public class CreateOrderCommand : IRequest<Guid>
{
    public OrderType OrderType { get; set; }

	[DefaultValue(1)]
	[Range(1, int.MaxValue)]
	public int Volume { get; set; }

	[DefaultValue("0.0")]
	[Range(typeof(decimal), "0.01", "1000000000")]
	public decimal Price { get; set; }

    public DateTime Expiration { get; set; }

    public string Ticker { get; set; }
}
