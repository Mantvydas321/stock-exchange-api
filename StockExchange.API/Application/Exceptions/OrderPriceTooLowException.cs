namespace StockExchange.API.Application.Exceptions;

public class OrderPriceTooLowException : Exception
{
	public OrderPriceTooLowException()
		: base("Order price can't be lower than 0.1")
	{
	}
}
