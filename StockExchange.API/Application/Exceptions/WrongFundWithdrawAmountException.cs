namespace StockExchange.API.Application.Exceptions;

public class WrongFundWithdrawAmountException : Exception
{
	public WrongFundWithdrawAmountException()
		:base("Withdraw amount must be more than 0.0")
	{
	}
}
