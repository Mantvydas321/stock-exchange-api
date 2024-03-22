namespace StockExchange.API.Application.Exceptions;

public class OrderVolumeTooLowException : Exception
{
	public OrderVolumeTooLowException()
		: base("Volume cannot be under 1")
	{
	}
}
