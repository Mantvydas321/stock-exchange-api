using Azure.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;

namespace StockExchange.API.Services;

public class SettlementService : ISettlementService
{
    private readonly DatabaseContext _database;
    private readonly ILogger<SettlementService> _logger;

    public SettlementService(DatabaseContext database, ILogger<SettlementService> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<bool> FindSettlement()
    {
        await using var transaction = await _database.Database.BeginTransactionAsync();
        
        var orderFill = await _database.OrderFills
            .Include(e => e.BuyOrder)
            .ThenInclude(e => e!.User)
            .Include(e => e.SellOrder)
            .ThenInclude(e => e!.User)
            .OrderBy(e => e.CreatedDate)
            .FirstOrDefaultAsync(e => e.Status == FillStatus.NotSettled);

        _logger.LogInformation("Finding settlement");
        if (orderFill == null)
        {
            _logger.LogInformation("No fill found to settle");
            return false;
        }

        var buyOrder = orderFill.BuyOrder!;
        var buyOrderUser = buyOrder!.User!;
        var sellOrder = orderFill.SellOrder!;
        var sellOrderUser = sellOrder!.User!;
        var priceSum = orderFill.Price * orderFill.Volume;

        var inventorySell = await _database.StockInventory.FirstAsync(stock => stock.UserId == sellOrderUser.Id && stock.Ticker == sellOrder.Ticker);
        var inventoryBuy = await _database.StockInventory.FirstOrDefaultAsync(stock => stock.UserId == buyOrderUser.Id && stock.Ticker == buyOrder.Ticker);

        // Check that buy user has enough balance to settle this fill 
        if (buyOrderUser.Balance < orderFill.Price)
        {
            _logger.LogInformation("You dont have enough money in your balance to settle this fill {}", orderFill.Id);
            orderFill.Status = FillStatus.Cancelled;
            await _database.SaveChangesAsync();
            return true;
        }

        // check that sell user has enough stocks to settle this fill
        if (inventorySell.Count < orderFill.Volume)
        {
            _logger.LogInformation("You dont have enough {} portfolio to settle this fill {}", sellOrder.Ticker, orderFill.Id);
            orderFill.Status = FillStatus.Cancelled;
            await _database.SaveChangesAsync();
            return true;
        }

        // Update sell order users balance
        sellOrderUser.Balance += priceSum;

        // Update buy order users balance
        buyOrderUser.Balance -= priceSum;

        // Update buy order users portfolio count
        if (inventoryBuy == null)
        {
            inventoryBuy = new StockInventoryEntity
            {
                Ticker = buyOrder.Ticker,
                Count = orderFill.Volume,
                UserId = buyOrderUser.Id,
            };
            _database.StockInventory.Add(inventoryBuy);
        }
        else
        {
            inventoryBuy.Count += orderFill.Volume;
        }

        // Create stock transaction history
        var transactionId = Guid.NewGuid();
        var stockTransactionEntity = new StockTransactionEntity
        {
            Id = transactionId,
            Type = TransactionType.Trade,
            FromUser = sellOrderUser,
            ToUser = buyOrderUser,
            FillId = orderFill.Id,
            Ticker = buyOrder.Ticker,
            Volume = orderFill.Volume,
            CreatedDate = DateTime.UtcNow,
        };
        _database.StockTransactions.Add(stockTransactionEntity);

        // Create balance transaction history
        var balanceTransactionentity = new BalanceTransactionEntity
        {
            Id = transactionId,
            Type = TransactionType.Trade,
            FromUser = buyOrderUser,
            ToUser = sellOrderUser,
            FillId = orderFill.Id,
            Amount = orderFill.Price,
            CreatedDate = DateTime.UtcNow,
        };
        _database.BalanceTransactions.Add(balanceTransactionentity);

        // Update sell order users portfolio count
        inventorySell.Count -= orderFill.Volume;

        // Update order fill status to settled
        orderFill.Status = FillStatus.Settled;

        await _database.SaveChangesAsync();

        await transaction.CommitAsync();
        
        _logger.LogInformation(
            "Updated balances for user {} to {} and user {} to {}",
            buyOrderUser.Id, buyOrderUser.Balance, sellOrderUser.Id, sellOrderUser.Balance
        );
        _logger.LogInformation(
            "Updated portfolio count for user {} to {} and user {} to {}", 
            buyOrderUser.Id, inventoryBuy.Count, sellOrderUser.Id, inventorySell.Count
        );
        _logger.LogInformation("Updated order fill status to settled for fill {}", orderFill.Id);

        return true;
    }
}