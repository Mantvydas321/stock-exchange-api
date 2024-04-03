using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;

namespace StockExchange.API.Services;

public class FulfilmentService : IFulfilmentService
{
    private readonly DatabaseContext _database;
    private readonly ILogger<FulfilmentService> _logger;

    public FulfilmentService(ILogger<FulfilmentService> logger, DatabaseContext database)
    {
        _logger = logger;
        _database = database;
    }

    public async Task<bool> FindFill(string ticker)
    {
        _logger.LogInformation("Finding fill for ticker {Ticker}", ticker);
        var fillPair = await FindOrderFillPair(ticker);
        if (fillPair == null)
        {
            _logger.LogInformation("No fill found for ticker {Ticker}", ticker);
            return false;
        }

        //TODO: Use a transaction and add concurrency token to the OrderEntity and OrderFillEntity
        
        var buyOrder = fillPair.BuyOrder;
        var sellOrder = fillPair.SellOrder;
        int fillVolume = Math.Min(buyOrder.VolumeRemaining, sellOrder.VolumeRemaining);
        
        // Create order fill
        var fill = new OrderFillEntity
        {
            Id = Guid.NewGuid(),
            BuyOrderId = buyOrder.Id,
            SellOrderId = sellOrder.Id,
            Volume = fillVolume,
            Price = buyOrder.Price,
            Status = FillStatus.NotSettled,
            CreatedDate = DateTime.UtcNow,
        };
        _database.OrderFills.Add(fill);

        // Update buy order volume status
        buyOrder.VolumeRemaining -= fillVolume;
        if (buyOrder.VolumeRemaining <= 0)
        {
            buyOrder.Status = OrderStatus.Filled;
        }
        else
        {
            buyOrder.Status = OrderStatus.PartiallyFilled;
        }

        // Update sell order volume and status
        sellOrder.VolumeRemaining -= fillVolume;
        if (sellOrder.VolumeRemaining <= 0)
        {
            sellOrder.Status = OrderStatus.Filled;
        }
        else
        {
            sellOrder.Status = OrderStatus.PartiallyFilled;
        }

        await _database.SaveChangesAsync();
        
        _logger.LogInformation("Fill found: Fill:{FillId}, Ticker:{Ticker}, Volume:{Volume}", fill.Id, ticker, fillVolume);
        _logger.LogInformation("Buy order updated: Fill:{FillId}, Volume:{VolumeRemaining}, Status:{Status}", fill.Id, buyOrder.VolumeRemaining, buyOrder.Status);
        _logger.LogInformation("Sell order updated: Fill:{FillId}, Volume:{VolumeRemaining}, Status:{Status}", fill.Id, sellOrder.VolumeRemaining, sellOrder.Status);

        return true;
    }

    private async Task<OrderFillPair?> FindOrderFillPair(string ticker)
    {
        var orders = await _database.Orders
            .Where(order => order.Ticker == ticker && (order.Status == OrderStatus.Unfilled || order.Status == OrderStatus.PartiallyFilled))
            .ToListAsync();

        var buyOrders = orders
            .Where(order => order.OrderType == OrderType.Buy)
            .OrderByDescending(order => order.Price)
            .ToList();

        var sellOrders = orders
            .Where(order => order.OrderType == OrderType.Sell)
            .OrderBy(order => order.Price)
            .ToList();

        foreach (var buy in buyOrders)
        {
            foreach (var sell in sellOrders)
            {
                if (buy.Price >= sell.Price)
                {
                    return new OrderFillPair(buy, sell);
                }
            }
        }

        return null;
    }
}

class OrderFillPair(OrderEntity buyOrder, OrderEntity sellOrder)
{
    public OrderEntity BuyOrder { get; private set; } = buyOrder;
    public OrderEntity SellOrder { get; private set; } = sellOrder;
}