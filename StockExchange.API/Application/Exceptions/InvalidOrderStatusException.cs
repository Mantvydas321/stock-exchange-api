using StockExchange.API.Application.Data;

namespace StockExchange.API.Application.Exceptions;

public class InvalidOrderStatusException : Exception
{
    public InvalidOrderStatusException(Guid orderId, OrderStatus status) 
        :base($"Order {orderId} has unexpected order status ${Enum.GetName(status)} ")
    {
    }
}
