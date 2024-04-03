namespace StockExchange.API.Services;

public interface IExpireService
{
	public Task FindExpiredOrder();
}
