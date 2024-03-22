namespace StockExchange.API.Application.Exceptions;

public class InsuficientStockException : Exception
{
	public InsuficientStockException(string ticker)
		:base($"Can't create sell order you dont have enough of this stock: { ticker }")
	{
	}
}
