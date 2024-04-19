using StockExchange.API.Database;

namespace StockExchange.API.Application.Data;

public class PortfolioData
{
    public string Ticker { get; set; }
    public int Count { get; set; }

	public override bool Equals(object? obj)
	{
		return obj is PortfolioData data &&
			   Ticker == data.Ticker &&
			   Count == data.Count;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Ticker, Count);
	}
}
