using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace stock_exchange_api.Database;

public class ActiveOrderEntityConfig : IEntityTypeConfiguration<ActiveOrderEntity>
{
    public void Configure(EntityTypeBuilder<ActiveOrderEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Volume).IsRequired();

        builder.Property(x => x.Price).IsRequired().HasPrecision(18, 2);

        builder.Property(x => x.Expiration).IsRequired();

        builder.Property(x => x.Status).IsRequired();

        builder
            .HasOne<StockEntity>(e => e.Stock)
            .WithMany(e => e.OrderSell)
            .HasForeignKey(e => e.Ticker)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasOne<UserEntity>(e => e.User)
            .WithMany(e => e.activeOrder)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasMany<OrderFillsEntity>(e => e.BuyFills)
            .WithOne(e => e.ActiveOrdersBuy)
            .HasForeignKey(e => e.BuyOrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasMany<OrderFillsEntity>(e => e.SellFills)
            .WithOne(e => e.ActiveOrdersSell)
            .HasForeignKey(e => e.SellOrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasOne<OrderHistoryEntity>(e => e.OrderHistory)
            .WithOne(e => e.ActiveOrder)
            .HasForeignKey<ActiveOrderEntity>(e => e.Id)
            .IsRequired();

    }
}
