namespace StockExchange.API.Application.Data;

public class OrderData
{
    public Guid Id { get; set; }
    public int Volume { get; set; }
    public decimal Price { get; set; }
    public DateTime Expiration { get; set; }
    public string Ticker { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    public OrderStatus Status { get; set; }
    public OrderType OrderType { get; set; }
}
