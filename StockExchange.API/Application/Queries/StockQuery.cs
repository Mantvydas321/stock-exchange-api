using MediatR;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;

namespace StockExchange.API.Application.Queries
{
    public class StockQuery : IRequest<StockData>
    {
        public string Ticker { get; set; }
    }
}
