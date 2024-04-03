using Microsoft.EntityFrameworkCore;
using System.Net;

namespace StockExchange.API.Database;

public class DatabaseContext : DbContext
{
    public DbSet<UserEntity> Users { get; set; }
    public DbSet<StockInventoryEntity> StockInventory { get; set; }
    public DbSet<StockEntity> Stocks { get; set; }
    public DbSet<OrderEntity> Orders { get; set; }
    public DbSet<OrderFillEntity> OrderFills { get; set; }
    public DbSet<StockTransactionEntity> StockTransactions { get; set; }
    public DbSet<BalanceTransactionEntity> BalanceTransactions { get; set; }

    public DatabaseContext(DbContextOptions options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserEntityConfig).Assembly);
    }
}