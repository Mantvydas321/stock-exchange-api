namespace StockExchange.API.Application.Exceptions;

public class OrderIsPartiallyFilledException : Exception
{
    public OrderIsPartiallyFilledException(Guid orderId)
        :base($"Order {orderId} is partially filled")
    {
    }
}
