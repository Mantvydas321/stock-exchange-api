using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json.Serialization;

namespace StockExchange.API.Application.Commands;

public class WithdrawPortfolioCommand : IRequest
{
    public string Ticker { get; set; }
    public int Count { get; set; }
}
