using StockExchange.API.Database;

namespace StockExchange.API.Services;

public class FulfilmentService: IFulfilmentService
{
    private readonly DatabaseContext _database;
    private readonly ILogger<FulfilmentService> _logger;

    public FulfilmentService(DatabaseContext database, ILogger<FulfilmentService> logger)
    {
        _database = database;
        _logger = logger;
    }

    public void FindFills()
    {
        var activeOrderEntity = _database.ActiveOrders.FirstOrDefault();
        _logger.LogInformation("FindFills {}", activeOrderEntity);
        
        //TODO search for matching orders and create order fills
    }
}