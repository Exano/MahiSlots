using MahiSlots.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MahiSlots.Infrastructure.Persistence.Configurations;

public sealed class AdminAdjustmentConfiguration : IEntityTypeConfiguration<AdminAdjustment>
{
    public void Configure(EntityTypeBuilder<AdminAdjustment> builder)
    {
        builder.ToTable("admin_adjustments");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("adjustment_id");
        builder.Property(a => a.AdminUserId).HasColumnName("admin_user_id").IsRequired();
        builder.Property(a => a.TargetWalletId).HasColumnName("target_wallet_id").IsRequired();
        builder.Property(a => a.Amount).HasColumnName("amount").IsRequired();
        builder.Property(a => a.Reason).HasColumnName("reason").HasMaxLength(500).IsRequired();
        builder.Property(a => a.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasIndex(a => a.AdminUserId);
        builder.HasIndex(a => a.TargetWalletId);

        builder.HasOne<User>().WithMany().HasForeignKey(a => a.AdminUserId);
        builder.HasOne<Wallet>().WithMany().HasForeignKey(a => a.TargetWalletId);
    }
}
