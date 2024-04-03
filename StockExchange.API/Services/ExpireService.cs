using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;

namespace StockExchange.API.Services
{
	public class ExpireService : IExpireService
	{
		private readonly DatabaseContext _database;
		private readonly ILogger<ExpireService> _logger;

		public ExpireService(DatabaseContext database, ILogger<ExpireService> logger)
		{
			_database = database;
			_logger = logger;
		}

		public async Task<bool> FindExpiredOrder()
		{
			var order = await _database.Orders.OrderBy(e => e.Expiration).FirstOrDefaultAsync(e => e.Status == OrderStatus.Unfilled || e.Status == OrderStatus.PartiallyFilled);
			if(order == null)
			{
				_logger.LogInformation("No expired order found");
				return false;
			}

			if (order.Expiration < DateTime.UtcNow)
			{
				order.Status = OrderStatus.Expired;
			}
			_logger.LogInformation("Stauts on order {} has been changed to Expired", order.Id);
			await _database.SaveChangesAsync();
			return true;
		}
	}
}
