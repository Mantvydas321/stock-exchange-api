namespace StockExchange.API.Application.Exceptions;

public class UnderAMinuteException : Exception
{
	public UnderAMinuteException()
		: base("Can't input 1 minute under current time")
	{
	}
}
