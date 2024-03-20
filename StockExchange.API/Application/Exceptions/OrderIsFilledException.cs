namespace StockExchange.API.Application.Exceptions;

public class OrderIsFilledException : Exception
{
    public OrderIsFilledException(Guid orderId)
        :base($"Order {orderId} is filled")
    {
    }
}
