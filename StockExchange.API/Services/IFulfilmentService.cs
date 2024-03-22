namespace StockExchange.API.Services;

public interface IFulfilmentService
{
    public Task<bool> FindFill(string ticker);
}