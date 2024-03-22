namespace StockExchange.API.Application.Exceptions
{
	public class WrongPortfolioDepositAmountException : Exception
	{
		public WrongPortfolioDepositAmountException()
			: base("Wrong deposit amount you can't depost less than 1")
		{
		}
	}
}
