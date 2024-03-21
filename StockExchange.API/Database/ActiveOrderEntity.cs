using StockExchange.API.Application.Data;

namespace StockExchange.API.Database;

public class ActiveOrderEntity
{
    public Guid Id { get; set; }
    public int Volume { get; set; }
    public decimal Price { get; set; }
    public DateTime Expiration { get; set; }
    public OrderStatus Status { get; set; }
    public OrderType OrderType { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }

    public string Ticker { get; set; }
    public StockEntity? Stock { get; set; }

    public Guid UserId { get; set; }
    public UserEntity? User { get; set; }

    public OrderHistoryEntity? OrderHistory { get; set; }
}
