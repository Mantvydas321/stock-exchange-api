using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StockExchange.API.Application.Commands;

public class WithdrawPortfolioCommand : IRequest
{
    public string Ticker { get; set; }
	[DefaultValue(0)]
	[Range(1, int.MaxValue)]
    public int Count { get; set; }
}
