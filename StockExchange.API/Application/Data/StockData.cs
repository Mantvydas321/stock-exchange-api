
namespace StockExchange.API.Application.Data;

public class StockData
{
    public string Ticker { get; set; }
    public string Name { get; set; }

	public override bool Equals(object? obj)
	{
		return obj is StockData data &&
			   Ticker == data.Ticker &&
			   Name == data.Name;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Ticker, Name);
	}
}
