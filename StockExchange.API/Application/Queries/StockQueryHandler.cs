using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;

namespace StockExchange.API.Application.Queries;

public class StockQueryHandler : IRequestHandler<StockQuery, StockData>
{
	private readonly DatabaseContext _database;

	public StockQueryHandler(DatabaseContext database)
	{
		_database = database;
	}

	async Task<StockData> IRequestHandler<StockQuery, StockData>.Handle(StockQuery request, CancellationToken cancellationToken)
	{
		var stocks = await _database.Stocks.FirstOrDefaultAsync(p => p.Ticker == request.Ticker, cancellationToken: cancellationToken)
			?? throw new StockItemNotFoundException(request.Ticker);

		return new StockData()
		{
			Ticker = stocks.Ticker,
			Name = stocks.Name
		};
	}
}
