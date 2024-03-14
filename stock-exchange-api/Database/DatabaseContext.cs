using Microsoft.EntityFrameworkCore;
using System.Net;

namespace stock_exchange_api.Database;

public class DatabaseContext : DbContext
{
    public DbSet<UserEntity> Users { get; set; }
    public DbSet<StockInventoryEntity> StockInventory { get; set; }
    public DbSet<StockEntity> Stocks { get; set; }
    public DbSet<OrderHistoryEntity> OrderHistory { get; set; }
    public DbSet<ActiveOrderEntity> ActiveOrders { get; set; }
    public DbSet<OrderFillsEntity> OrderFills { get; set; }

    public DatabaseContext(DbContextOptions options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserEntityConfig).Assembly);
    }
}