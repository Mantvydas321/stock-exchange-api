namespace stock_exchange_api.Database;

public class OrderFillsEntity
{
    public Guid Id { get; set; }
    public int Volume { get; set; }
    public decimal Price { get; set; }
    public int Settled { get; set; }
    
    public Guid BuyOrderId { get; set; }
    public OrderHistoryEntity BuyOrderHistory { get; set; } = new();
    public ActiveOrderEntity ActiveOrdersBuy { get; set; } = new();

    public Guid SellOrderId { get; set; }
    public OrderHistoryEntity SellOrderHistory { get; set; } = new();
    public ActiveOrderEntity ActiveOrdersSell { get; set; } = new();
}
