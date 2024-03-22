namespace StockExchange.API.Application.Exceptions;

public class WrongPortfolioWithdrawAmountException : Exception
{
	public WrongPortfolioWithdrawAmountException()
		: base("Withdraw amount must be more than 0")
	{
	}
}
