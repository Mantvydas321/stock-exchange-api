namespace stock_exchange_api.Application.Exceptions;

public class InsufficientStockQuantityException : Exception
{
    public InsufficientStockQuantityException()
        :base($"Insuficcient Stock Quantity")
    {
    }
}
