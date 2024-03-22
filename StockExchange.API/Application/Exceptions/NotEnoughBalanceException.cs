namespace StockExchange.API.Application.Exceptions;

public class NotEnoughBalanceException : Exception
{
	public NotEnoughBalanceException()
		:base("Not enoug money in your balance")
	{
	}
}
