namespace StockExchange.API.Services;

public interface IFulfilmentService
{
    public Task FindFills(string ticker);
}