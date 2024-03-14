namespace stock_exchange_api.Database;

public class StockEntity
{
    public string Ticker { get; set; }
    public string Name { get; set; }
    public List<StockInventoryEntity> StockInventory { get; set; } = new();
    public List<OrderHistoryEntity> OrderBuy { get; set; } = new();
    public List<ActiveOrderEntity> OrderSell { get; set; } = new();
}
