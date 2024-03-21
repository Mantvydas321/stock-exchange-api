using StockExchange.API.Application.Data;
using StockExchange.API.Database;

namespace StockExchange.API.Services;

public class FulfilmentService : IFulfilmentService
{
	private readonly IOrderBookService _orderBook;
	private readonly DatabaseContext _database;
	private readonly ILogger<FulfilmentService> _logger;

	public FulfilmentService(ILogger<FulfilmentService> logger, IOrderBookService orderBook, DatabaseContext database)
	{
		_logger = logger;
		_orderBook = orderBook;
		_database = database;
	}

	public Task Startup()
	{
		
		// TODO Load unfilled order from database
		return Task.CompletedTask;
	}

	public async Task FindFills(string ticker)
	{
		while (true)
		{
			OrderFillPair? fill = FindFirstFill(ticker);
			if (fill == null)
			{
				_logger.LogInformation("No fill found for this ticker");
				return;
			}

			var buyOrder = fill.BuyOrder;
			var sellOrder = fill.SellOrder;
			int volume = Math.Min(fill.BuyOrder.Volume, fill.SellOrder.Volume);
			
			
			OrderFillEntity fillEntity = new OrderFillEntity
			{
				Id = Guid.NewGuid(),
				BuyOrderId = buyOrder.Id,
				SellOrderId = sellOrder.Id,
				Volume = volume,
				Price = buyOrder.Price,
				Status = FillStatus.NotSettled,
			};
			
			_database.OrderFills.Add(fillEntity);
			await _database.SaveChangesAsync();

			buyOrder.Volume -= volume;
			sellOrder.Volume -= volume;
			
			if (buyOrder.Volume <= 0)
			{
				_orderBook.RemoveOrder(buyOrder);
				// TODO update buy order status in DB 
			}
			
			if (sellOrder.Volume <= 0)
			{
				_orderBook.RemoveOrder(sellOrder);
				// TODO sell buy order status in DB 
			}
			
			_logger.LogInformation("check after order update buy fill volume {}", buyOrder.Volume);
			_logger.LogInformation("check after order update sell fill volume {}", sellOrder.Volume);

			return;
		}
	}

	private OrderFillPair? FindFirstFill(string ticker)
	{
		var buyOrders = _orderBook.Orders
			.Where(order => order.Ticker == ticker && order.OrderType == OrderType.Buy)
			.OrderByDescending(order => order.Price)
			.ToList();

		var sellOrders = _orderBook.Orders
		   .Where(order => order.Ticker == ticker && order.OrderType == OrderType.Sell)
		   .OrderBy(order => order.Price)
		   .ToList();

		foreach (var buy in buyOrders)
		{
			foreach (var sell in sellOrders)
			{
				if (buy.Price >= sell.Price && sell.Volume > 0 && buy.Volume > 0)
				{
					return new OrderFillPair() {BuyOrder = buy, SellOrder = sell};
				}
			}
		}
		return null;
	}
}

public class OrderFillPair
{
	public required ActiveOrder BuyOrder { get; set; }
	public required ActiveOrder SellOrder { get; set; }
}