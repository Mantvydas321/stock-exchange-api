using MediatR;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace StockExchange.API.Application.Commands;

public class DepositFundsCommand : IRequest
{
	[DefaultValue("0.0")]
	[Range(typeof(decimal), "0.01", "1000000000")]
	public decimal Balance { get; set; }
}
