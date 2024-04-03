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

		public async Task FindExpiredOrder()
		{
			var orders = await _database.Orders
				.Where(e => e.Status == OrderStatus.Active && e.Expiration < DateTime.UtcNow)
				.ToListAsync();

			if(orders.Count == 0)
			{
				_logger.LogInformation("No expired order found");
			}

			foreach (var order in orders)
			{
				order.Status = OrderStatus.Expired;
				_logger.LogInformation("Status on order {} has been changed to Expired", order.Id);
			}

			await _database.SaveChangesAsync();
		}
	}
}
