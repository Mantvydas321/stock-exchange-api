namespace stock_exchange_api.Database;

public class OrderFillsEntity
{
    public Guid Id { get; set; }
    public int Volume { get; set; }
    public decimal Price { get; set; }
    public int Settled { get; set; }
    
    public Guid BuyOrderId { get; set; }
    public OrderHistoryEntity BuyOrderHistory { get; set; }
    public ActiveOrderEntity ActiveOrdersBuy { get; set; }


    public Guid SellOrderId { get; set; }
    public OrderHistoryEntity SellOrderHistory { get; set; }
    public ActiveOrderEntity ActiveOrdersSell { get; set; }
}
