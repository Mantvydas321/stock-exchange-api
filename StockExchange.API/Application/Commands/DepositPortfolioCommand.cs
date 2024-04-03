using MediatR;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace StockExchange.API.Application.Commands;

public class DepositPortfolioCommand : IRequest
{
    public string Ticker { get; set; }
	[DefaultValue(0)]
	[Range(1, int.MaxValue)]
	public int Count { get; set; }
}
