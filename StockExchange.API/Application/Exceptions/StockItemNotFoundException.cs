namespace StockExchange.API.Application.Exceptions;

public class StockItemNotFoundException : Exception
{
    public StockItemNotFoundException(string Ticker)
        : base($"Stock with ticker {Ticker} was not found.")
    {
    }
}
