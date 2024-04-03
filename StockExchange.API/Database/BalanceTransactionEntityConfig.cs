using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using StockExchange.API.Application.Data;

namespace StockExchange.API.Database;

public class BalanceTransactionEntityConfig : IEntityTypeConfiguration<BalanceTransactionEntity>
{
	public void Configure(EntityTypeBuilder<BalanceTransactionEntity> builder)
	{
		builder.HasKey(t => t.Id);
		builder.Property(t => t.Id).IsRequired();

		builder.Property(t => t.Amount).IsRequired().HasPrecision(18, 2);

		builder.Property(t => t.CreatedDate).IsRequired();

		builder.Property(t => t.FillId).IsRequired(false);

		builder.Property(x => x.Type)
			.HasConversion(new EnumToStringConverter<TransactionType>())
			.IsRequired();

		builder
			.HasOne<UserEntity>(e => e.ToUser)
			.WithMany(e => e.ToBalanceTransactions)
			.HasForeignKey(e => e.ToUserId)
			.OnDelete(DeleteBehavior.Restrict);

		builder
			.HasOne<UserEntity>(e => e.FromUser)
			.WithMany(e => e.FromBalanceTransactions)
			.HasForeignKey(e => e.FromUserId)
			.OnDelete(DeleteBehavior.Restrict);

		builder
			.HasOne<OrderFillEntity>(e => e.Fill)
			.WithMany(e => e.BalanceTransactions)
			.HasForeignKey(e => e.FillId)
			.OnDelete(DeleteBehavior.Restrict)
			.IsRequired(false);
	}
}
