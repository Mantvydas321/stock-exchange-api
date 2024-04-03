namespace StockExchange.API.Services;

public interface ISettlementService
{
	public Task<bool> FindSettlement();
}
