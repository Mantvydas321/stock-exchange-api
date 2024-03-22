namespace StockExchange.API.Application.Data;

public class OrderData
{
    public required Guid Id { get; set; }
    public required int VolumeRequested { get; set; }
    public required int VolumeRemaining { get; set; }
    public required decimal Price { get; set; }
    public required DateTime Expiration { get; set; }
    public required string Ticker { get; set; }
    public required DateTime CreatedDate { get; set; }
    public required DateTime ModifiedDate { get; set; }
    public required OrderStatus Status { get; set; }
    public required OrderType OrderType { get; set; }
}
