namespace StockExchange.API.Services;

public class StockService : IStockService
{
    public Task<List<string>> GetTickers()
    {
        //TODO: Read tickers from a database
        return Task.FromResult(new List<string>() { "EQNR" });
    }
}