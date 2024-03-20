using MediatR;

namespace StockExchange.API.Application.Commands;

public class DepositPortfolioCommand : IRequest
{
    public string Ticker { get; set; }
    public int Count { get; set; }
}
