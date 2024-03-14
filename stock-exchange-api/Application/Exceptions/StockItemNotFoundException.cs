namespace stock_exchange_api.Application.Exceptions;

public class StockItemNotFoundException : Exception
{
    public StockItemNotFoundException(string Ticker)
        : base($"Stock with ticker {Ticker} was not found.")
    {
    }
}
