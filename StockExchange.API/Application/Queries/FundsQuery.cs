using MediatR;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;

namespace StockExchange.API.Application.Queries;

public class FundsQuery : IRequest<FundData>
{
}
