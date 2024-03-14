namespace stock_exchange_api.Database;

public class StockInventoryEntity
{
    public Guid UserId { get; set; }
    public UserEntity User { get; set; }

    public string Ticker { get; set; }
    public StockEntity Stock { get; set; }
    
    public int Count { get; set; }
}
