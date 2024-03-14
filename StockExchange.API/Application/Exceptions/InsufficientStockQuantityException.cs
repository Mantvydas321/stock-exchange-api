namespace StockExchange.API.Application.Exceptions;

public class InsufficientStockQuantityException : Exception
{
    public InsufficientStockQuantityException()
        :base($"Insuficcient Stock Quantity")
    {
    }
}
