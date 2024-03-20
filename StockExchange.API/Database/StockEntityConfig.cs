using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace StockExchange.API.Database;

public class StockEntityConfig : IEntityTypeConfiguration<StockEntity>
{
    public void Configure(EntityTypeBuilder<StockEntity> builder)
    {
        builder.HasKey(x => x.Ticker);
        builder.Property(x => x.Ticker).ValueGeneratedNever();

        builder.Property(x => x.Name).IsRequired();

        builder
            .HasMany<StockInventoryEntity>(e => e.StockInventory)
            .WithOne(e => e.Stock)
            .HasForeignKey(e => e.Ticker)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasMany<OrderHistoryEntity>(e => e.HistoricOrders)
            .WithOne(e => e.Stock)
            .HasForeignKey(e => e.Ticker)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasMany<ActiveOrderEntity>(e => e.ActiveOrders)
            .WithOne(e => e.Stock)
            .HasForeignKey(e => e.Ticker)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}
