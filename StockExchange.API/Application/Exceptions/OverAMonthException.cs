namespace StockExchange.API.Application.Exceptions;

public class OverAMonthException : Exception
{
	public OverAMonthException()
		: base("Can't input over a month")
	{
	}
}
