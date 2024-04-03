using System.ComponentModel.DataAnnotations;
using StockExchange.API.Application.Data;

namespace StockExchange.API.Database;

public class OrderEntity
{
    public Guid Id { get; set; }
    public OrderType OrderType { get; set; }
    public decimal Price { get; set; }
    
    public int VolumeRequested { get; set; }
    public int VolumeRemaining { get; set; }
    
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    public DateTime Expiration { get; set; }
    public OrderStatus Status { get; set; }

    public Guid UserId { get; set; }
    public UserEntity? User { get; set; }

    public string Ticker { get; set; }
    public StockEntity? Stock { get; set; }

    public List<OrderFillEntity> BuyFills { get; set; } = new();
    public List<OrderFillEntity> SellFills { get; set; } = new();
    
    [Timestamp]
    public byte[] Version { get; set; }
}
