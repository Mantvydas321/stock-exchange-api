using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using StockExchange.API.Application.Data;

namespace StockExchange.API.Database;

public class OrderFillEntityConfig : IEntityTypeConfiguration<OrderFillEntity>
{
    public void Configure(EntityTypeBuilder<OrderFillEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Volume).IsRequired();

        builder.Property(x => x.Price).IsRequired().HasPrecision(18, 2);

        builder.Property(x => x.Status)
            .HasConversion(new EnumToStringConverter<FillStatus>())
            .IsRequired();

        builder.Property(x => x.CreatedDate).IsRequired();

        builder
            .HasOne<OrderEntity>(e => e.BuyOrder)
            .WithMany(e => e.BuyFills)
            .HasForeignKey(e => e.BuyOrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasOne<OrderEntity>(e => e.SellOrder)
            .WithMany(e => e.SellFills)
            .HasForeignKey(e => e.SellOrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

		builder
	        .HasMany<StockTransactionEntity>(e => e.StockTransactions)
	        .WithOne(e => e.Fill)
	        .HasForeignKey(e => e.FillId)
	        .OnDelete(DeleteBehavior.Restrict)
	        .IsRequired();

		builder
	        .HasMany<BalanceTransactionEntity>(e => e.BalanceTransactions)
	        .WithOne(e => e.Fill)
	        .HasForeignKey(e => e.FillId)
	        .OnDelete(DeleteBehavior.Restrict)
	        .IsRequired();

	}
}
