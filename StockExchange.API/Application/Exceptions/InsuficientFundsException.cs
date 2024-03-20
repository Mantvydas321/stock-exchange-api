namespace StockExchange.API.Application.Exceptions;

public class InsuficientFundsException : Exception
{
    public InsuficientFundsException()
        :base($"Insuficcient Funds")
    {
    }
}
