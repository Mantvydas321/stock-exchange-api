using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using StockExchange.API.Application.Data;

namespace StockExchange.API.Database;

public class StockTransactionEntityConfig : IEntityTypeConfiguration<StockTransactionEntity>
{
	public void Configure(EntityTypeBuilder<StockTransactionEntity> builder)
	{
		builder.HasKey(t => t.Id);
		builder.Property(t => t.Id).IsRequired();

		builder.Property(t => t.Volume).IsRequired();

		builder.Property(t => t.CreatedDate).IsRequired();

		builder.Property(t => t.FillId).IsRequired(false);

		builder.Property(x => x.Type)
			.HasConversion(new EnumToStringConverter<TransactionType>())
			.IsRequired();

		builder
			.HasOne<StockEntity>(e => e.Stock)
			.WithMany(e => e.StockTransactions)
			.HasForeignKey(e => e.Ticker)
			.OnDelete(DeleteBehavior.Restrict)
			.IsRequired();

		builder
			.HasOne<UserEntity>(e => e.ToUser)
			.WithMany(e => e.ToStockTransactions)
			.HasForeignKey(e => e.ToUserId)
			.OnDelete(DeleteBehavior.Restrict);

		builder
			.HasOne<UserEntity>(e => e.FromUser)
			.WithMany(e => e.FromStockTransactions)
			.HasForeignKey(e => e.FromUserId)
			.OnDelete(DeleteBehavior.Restrict);

		builder
			.HasOne<OrderFillEntity>(e => e.Fill)
			.WithMany(e => e.StockTransactions)
			.HasForeignKey(e => e.FillId)
			.OnDelete(DeleteBehavior.Restrict)
			.IsRequired(false);
	}
}
