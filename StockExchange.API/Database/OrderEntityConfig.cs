using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using StockExchange.API.Application.Data;

namespace StockExchange.API.Database;

public class OrderEntityConfig : IEntityTypeConfiguration<OrderEntity>
{
    public void Configure(EntityTypeBuilder<OrderEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Price).IsRequired().HasPrecision(18, 2);

        builder.Property(x => x.Expiration).IsRequired();

        builder.Property(x => x.VolumeRequested).IsRequired();
        builder.Property(x => x.VolumeRemaining).IsRequired();

        builder.Property(x => x.Status)
            .HasConversion(new EnumToStringConverter<OrderStatus>())
            .IsRequired();

        builder.Property(x => x.OrderType)
            .HasConversion(new EnumToStringConverter<OrderType>())
            .IsRequired();

        builder.Property(x => x.CreatedDate).IsRequired();

        builder.Property(x => x.ModifiedDate).IsRequired();

        builder
            .HasOne<StockEntity>(e => e.Stock)
            .WithMany(e => e.Orders)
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
            .HasMany<OrderFillEntity>(e => e.SellFills)
            .WithOne(e => e.SellOrder)
            .HasForeignKey(e => e.SellOrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasMany<OrderFillEntity>(e => e.BuyFills)
            .WithOne(e => e.BuyOrder)
            .HasForeignKey(e => e.BuyOrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}
