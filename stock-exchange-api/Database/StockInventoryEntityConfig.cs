using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace stock_exchange_api.Database;

public class StockInventoryEntityConfig : IEntityTypeConfiguration<StockInventoryEntity>
{
    public void Configure(EntityTypeBuilder<StockInventoryEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Count).IsRequired();

        builder
            .HasOne<UserEntity>(e => e.User)
            .WithMany(e => e.stockInventories)
            .HasForeignKey(e => e.UserId)
            .IsRequired();

        builder
            .HasOne<StockEntity>(e => e.Stock)
            .WithMany(e => e.StockInventory)
            .HasForeignKey(e => e.Ticker)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}
