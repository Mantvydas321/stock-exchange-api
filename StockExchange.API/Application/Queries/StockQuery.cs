using MediatR;
using StockExchange.API.Database;

namespace StockExchange.API.Application.Queries
{
    public class StockQuery : IRequest<StockEntity>
    {
        public string Ticker { get; set; }
    }
}
