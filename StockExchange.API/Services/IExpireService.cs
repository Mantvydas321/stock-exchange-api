namespace StockExchange.API.Services;

public interface IExpireService
{
	public Task<bool> FindExpiredOrder();
}
