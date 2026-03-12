using MahiSlots.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MahiSlots.Infrastructure.Persistence.Configurations;

public sealed class WalletConfiguration : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.ToTable("wallets", t =>
        {
            t.HasCheckConstraint("ck_wallet_balance_nonnegative", "current_balance >= 0");
        });

        builder.HasKey(w => w.Id);
        builder.Property(w => w.Id).HasColumnName("wallet_id");
        builder.Property(w => w.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(w => w.CurrentBalance).HasColumnName("current_balance").IsRequired();
        builder.Property(w => w.UpdatedAt).HasColumnName("updated_at").IsRequired();
        builder.Property(w => w.LastTopOffAt).HasColumnName("last_top_off_at");

        builder.HasIndex(w => w.UserId).IsUnique();
        builder.HasOne<User>().WithOne().HasForeignKey<Wallet>(w => w.UserId);
    }
}
