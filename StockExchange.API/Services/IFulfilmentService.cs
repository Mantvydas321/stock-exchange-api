namespace StockExchange.API.Services;

public interface IFulfilmentService
{
    public Task Startup();
    
    public Task FindFills(string ticker);
}