using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace StockExchange.API.Database;

public class UserEntityConfig : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Name).IsRequired();
        builder.Property(x => x.Email).IsRequired();

        builder.Property(x => x.Balance).IsRequired().HasPrecision(18, 2);

        builder.Property(x => x.APIkey).IsRequired();
        builder.HasIndex(x => x.APIkey).IsUnique();

        builder
            .HasMany<StockInventoryEntity>(e => e.stockInventories)
            .WithOne(e => e.User)
            .HasForeignKey(e => e.UserId)
            .IsRequired();

        builder
            .HasMany<OrderEntity>(e => e.OrderHistory)
            .WithOne(e => e.User)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasMany<StockTransactionEntity>(e => e.ToStockTransactions)
            .WithOne(e => e.ToUser)
            .HasForeignKey(e => e.ToUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany<StockTransactionEntity>(e => e.FromStockTransactions)
            .WithOne(e => e.FromUser)
            .HasForeignKey(e => e.FromUserId)
            .OnDelete(DeleteBehavior.Restrict);

		builder
	        .HasMany<BalanceTransactionEntity>(e => e.FromBalanceTransactions)
	        .WithOne(e => e.FromUser)
	        .HasForeignKey(e => e.FromUserId)
	        .OnDelete(DeleteBehavior.Restrict);

		builder
			.HasMany<BalanceTransactionEntity>(e => e.ToBalanceTransactions)
			.WithOne(e => e.ToUser)
	        .HasForeignKey(e => e.ToUserId)
	        .OnDelete(DeleteBehavior.Restrict);
	}
}