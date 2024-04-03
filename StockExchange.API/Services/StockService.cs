using Microsoft.EntityFrameworkCore;
using StockExchange.API.Database;

namespace StockExchange.API.Services;

public class StockService : IStockService
{
	private readonly DatabaseContext _database;

	public StockService(DatabaseContext database)
	{
		_database = database;
	}

	public async Task<List<string>> GetTickers()
    {
		List<StockEntity> tickers = await _database.Stocks.ToListAsync();
		List<string> tickerSymbols = new List<string>();

		foreach (var ticker in tickers)
		{
			tickerSymbols.Add(ticker.Ticker);
		}

		return tickerSymbols;
	}
}