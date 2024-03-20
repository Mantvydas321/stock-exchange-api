namespace StockExchange.API.Database;

public class StockEntity
{
    public string Ticker { get; set; }
    public string Name { get; set; }
    public List<StockInventoryEntity> StockInventory { get; set; } = new();
    public List<OrderHistoryEntity> HistoricOrders { get; set; } = new();
    public List<ActiveOrderEntity> ActiveOrders { get; set; } = new();
}
