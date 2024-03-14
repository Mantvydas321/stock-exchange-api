using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace stock_exchange_api.Database;

public class OrderHistoryEntityConfig : IEntityTypeConfiguration<OrderHistoryEntity>
{
    public void Configure(EntityTypeBuilder<OrderHistoryEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Price).IsRequired().HasPrecision(18, 2);

        builder.Property(x => x.Expiration).IsRequired();

        builder.Property(x => x.Status).IsRequired();

        builder
            .HasOne<StockEntity>(e => e.Stock)
            .WithMany(e => e.OrderBuy)
            .HasForeignKey(e => e.Ticker)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasOne<UserEntity>(e => e.User)
            .WithMany(e => e.OrderHistory)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasMany<OrderFillsEntity>(e => e.SellFills)
            .WithOne(e => e.SellOrderHistory)
            .HasForeignKey(e => e.SellOrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasMany<OrderFillsEntity>(e => e.BuyFills)
            .WithOne(e => e.BuyOrderHistory)
            .HasForeignKey(e => e.BuyOrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasOne<ActiveOrderEntity>(e => e.ActiveOrder)
            .WithOne(e => e.OrderHistory)
            .HasForeignKey<ActiveOrderEntity>(e => e.Id);

    }
}
