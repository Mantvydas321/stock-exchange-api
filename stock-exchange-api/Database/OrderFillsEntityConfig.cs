using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace stock_exchange_api.Database;

public class OrderFillsEntityConfig : IEntityTypeConfiguration<OrderFillsEntity>
{
    public void Configure(EntityTypeBuilder<OrderFillsEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Volume).IsRequired();

        builder.Property(x => x.Price).IsRequired().HasPrecision(18, 2);

        builder.Property(x => x.Settled).IsRequired();

        builder
            .HasOne<OrderHistoryEntity>(e => e.BuyOrderHistory)
            .WithMany(e => e.BuyFills)
            .HasForeignKey(e => e.BuyOrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasOne<OrderHistoryEntity>(e => e.SellOrderHistory)
            .WithMany(e => e.SellFills)
            .HasForeignKey(e => e.SellOrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();


        builder
            .HasOne<ActiveOrderEntity>(e => e.ActiveOrdersBuy)
            .WithMany(e => e.BuyFills)
            .HasForeignKey(e => e.BuyOrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasOne<ActiveOrderEntity>(e => e.ActiveOrdersSell)
            .WithMany(e => e.SellFills)
            .HasForeignKey(e => e.SellOrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}
