namespace StockExchange.API.Application.Exceptions
{
	public class WrongFundDepositAmountException : Exception
	{
		public WrongFundDepositAmountException()
			: base("Wrong deposit amount you can't deposit less than 0.01")
		{
		}
	}
}
