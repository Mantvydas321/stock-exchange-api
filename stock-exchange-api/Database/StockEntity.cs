namespace stock_exchange_api.Database;

public class StockEntity
{
    public string Ticker { get; set; }
    public string Name { get; set; }
    public List<StockInventoryEntity> StockInventory { get; set; }
    public List<OrderHistoryEntity> OrderBuy { get; set; }
    public List<ActiveOrderEntity> OrderSell { get; set; }
}
