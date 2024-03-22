namespace StockExchange.API.Services;

public interface IStockService
{
    public Task<List<string>> GetTickers();
}