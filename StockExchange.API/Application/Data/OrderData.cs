namespace StockExchange.API.Application.Data;

public class OrderData
{
    public int Volume;
    public decimal Price;
    public DateTime Expiration;
    public int Status;
    public string Ticker;
    public OrderType OrderType;
}
