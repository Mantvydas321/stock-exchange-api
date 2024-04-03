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

        await using var transaction = await _database.Database.BeginTransactionAsync();

        var buyOrder = await _database.Orders.FirstAsync(e => e.Id == fillPair.BuyOrderId);
        var sellOrder =  await _database.Orders.FirstAsync(e => e.Id == fillPair.SellOrderId);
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
            buyOrder.Status = OrderStatus.Completed;
        }

        // Update sell order volume and status
        sellOrder.VolumeRemaining -= fillVolume;
        if (sellOrder.VolumeRemaining <= 0)
        {
            sellOrder.Status = OrderStatus.Completed;
        }

        await _database.SaveChangesAsync();
        await transaction.CommitAsync();
        
        _logger.LogInformation("Fill found: Fill:{FillId}, Ticker:{Ticker}, Volume:{Volume}", fill.Id, ticker, fillVolume);
        _logger.LogInformation("Buy order updated: Fill:{FillId}, Volume:{VolumeRemaining}, Status:{Status}", fill.Id, buyOrder.VolumeRemaining, buyOrder.Status);
        _logger.LogInformation("Sell order updated: Fill:{FillId}, Volume:{VolumeRemaining}, Status:{Status}", fill.Id, sellOrder.VolumeRemaining, sellOrder.Status);

        return true;
    }

    private async Task<OrderFillPair?> FindOrderFillPair(string ticker)
    {
        var orders = await _database.Orders
            .AsNoTracking()
            .Where(order => order.Ticker == ticker && order.Status == OrderStatus.Active && order.Expiration > DateTime.UtcNow)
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
                    return new OrderFillPair(buy.Id, sell.Id);
                }
            }
        }

        return null;
    }
}

class OrderFillPair(Guid buyOrderId, Guid sellOrderId)
{
    public Guid BuyOrderId { get; private set; } = buyOrderId;
    public Guid SellOrderId { get; private set; } = sellOrderId;
}