namespace StockExchange.API.Database;

public class StockEntity
{
    public string Ticker { get; set; }
    public string Name { get; set; }
    public List<StockInventoryEntity> StockInventory { get; set; } = new();
    public List<OrderEntity> Orders { get; set; } = new();
    public List<StockTransactionEntity> StockTransactions { get; set; }
}
