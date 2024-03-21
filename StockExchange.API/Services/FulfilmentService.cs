using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;

namespace StockExchange.API.Services;

public class FulfilmentService : IFulfilmentService
{
	private readonly DatabaseContext _database;
	private readonly ILogger<FulfilmentService> _logger;

	public FulfilmentService(DatabaseContext database, ILogger<FulfilmentService> logger)
	{
		_database = database;
		_logger = logger;
	}

	public async Task FindFills(string ticker)
	{
		while (true)
		{
			OrderFillsEntity? fill = await FindFirstFill(ticker);
			if (fill == null)
			{
				_logger.LogInformation("No fill found for this ticker");
				return;
			}
			_logger.LogInformation("check before order update fill status {}, fill price {}, fill volume {}", fill.Status, fill.Price, fill.Volume);
			var buyOrder = fill.BuyOrderHistory;
			var sellOrder = fill.SellOrderHistory;
			buyOrder.Volume -= fill.Volume;
			sellOrder.Volume -= fill.Volume;


			if (buyOrder.Volume <= 0)
			{
				buyOrder.Status = OrderStatus.Filled;
				_database.ActiveOrders.Where(e => e.Id == buyOrder.Id).ExecuteDelete();
			}
			else
			{
				buyOrder.Status = OrderStatus.PartiallyFilled;

			}
			if (sellOrder.Volume <= 0)
			{
				sellOrder.Status = OrderStatus.Filled;
				_database.ActiveOrders.Where(e => e.Id == sellOrder.Id).ExecuteDelete();
			}
			else
			{
				sellOrder.Status = OrderStatus.PartiallyFilled;
			}
			_logger.LogInformation("check after order update buy fill volume {}, buy fill status {}", buyOrder.Volume, buyOrder.Status);
			_logger.LogInformation("check after order update sell fill volume {}, sell fill status {}", sellOrder.Volume, sellOrder.Status);

			_database.OrderFills.Add(fill);
			await _database.SaveChangesAsync();
			return;
		}
	}

	private async Task<OrderFillsEntity?> FindFirstFill(string ticker)
	{
		var buyOrders = await _database.ActiveOrders
			.Where(order => order.Ticker == ticker && order.OrderType == OrderType.Buy)
			.Include(order => order.OrderHistory)
			.OrderByDescending(order => order.Price)
			.ToListAsync();

		var sellOrders = await _database.ActiveOrders
		   .Where(order => order.Ticker == ticker && order.OrderType == OrderType.Sell)
		   .Include(order => order.OrderHistory)
		   .OrderBy(order => order.Price)
		   .ToListAsync();


		foreach (var buy in buyOrders)
		{
			foreach (var sell in sellOrders)
			{
				if (buy.Price >= sell.Price && sell.Volume > 0 && buy.Volume > 0)
				{
					var fillVolume = Math.Min(buy.Volume, sell.Volume);
					var fillId = Guid.NewGuid();
					OrderFillsEntity orderFill = new OrderFillsEntity
					{
						Id = fillId,
						BuyOrderId = buy.Id,
						SellOrderId = sell.Id,
						BuyOrderHistory = buy.OrderHistory,
						SellOrderHistory = sell.OrderHistory,
						Volume = fillVolume,
						Price = buy.Price,
						Status = FillStatus.NotSettled,
					};
					return orderFill;
				}
			}
		}
		return null;
	}

}