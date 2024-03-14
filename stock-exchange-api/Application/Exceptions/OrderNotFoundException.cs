namespace stock_exchange_api.Application.Exceptions;

public class OrderNotFoundException : Exception
{
    public OrderNotFoundException(Guid orderId)
        : base($"Order with Order Id {orderId} was not found.")
    {
    }
}
