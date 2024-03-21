using StockExchange.API.Application.Data;

namespace StockExchange.API.Database;

public class OrderFillsEntity
{
    public Guid Id { get; set; }
    public int Volume { get; set; }
    public decimal Price { get; set; }
    public FillStatus Status { get; set; }
    
    public Guid BuyOrderId { get; set; }
    public OrderHistoryEntity? BuyOrderHistory { get; set; }

    public Guid SellOrderId { get; set; }
    public OrderHistoryEntity? SellOrderHistory { get; set; }
}
