using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace stock_exchange_api.Database;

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
            .HasMany<ActiveOrderEntity>(e => e.activeOrder)
            .WithOne(e => e.User)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasMany<OrderHistoryEntity>(e => e.OrderHistory)
            .WithOne(e => e.User)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}