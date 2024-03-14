namespace stock_exchange_api.Application.Exceptions;

public class OrderIsNotYoursException : Exception
{
    public OrderIsNotYoursException(Guid orderId)
        : base($"Order {orderId} is not yours")
    {
    }
}
