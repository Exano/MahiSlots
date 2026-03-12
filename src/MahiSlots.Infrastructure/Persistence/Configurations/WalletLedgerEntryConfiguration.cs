using MahiSlots.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MahiSlots.Infrastructure.Persistence.Configurations;

public sealed class WalletLedgerEntryConfiguration : IEntityTypeConfiguration<WalletLedgerEntry>
{
    public void Configure(EntityTypeBuilder<WalletLedgerEntry> builder)
    {
        builder.ToTable("wallet_ledger_entries", t =>
        {
            t.HasCheckConstraint("ck_ledger_amount_nonzero", "amount <> 0");
        });

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("ledger_entry_id");
        builder.Property(e => e.WalletId).HasColumnName("wallet_id").IsRequired();
        builder.Property(e => e.EventType).HasColumnName("event_type").HasConversion<string>().HasMaxLength(64).IsRequired();
        builder.Property(e => e.Amount).HasColumnName("amount").IsRequired();
        builder.Property(e => e.BalanceBefore).HasColumnName("balance_before").IsRequired();
        builder.Property(e => e.BalanceAfter).HasColumnName("balance_after").IsRequired();
        builder.Property(e => e.SpinId).HasColumnName("spin_id");
        builder.Property(e => e.AdminAdjustmentId).HasColumnName("admin_adjustment_id");
        builder.Property(e => e.IdempotencyKey).HasColumnName("idempotency_key").HasMaxLength(256);
        builder.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasIndex(e => new { e.WalletId, e.CreatedAt })
            .IsDescending(false, true)
            .HasDatabaseName("ix_wallet_ledger_entries_wallet_id_created_at_desc");

        builder.HasIndex(e => new { e.WalletId, e.IdempotencyKey })
            .IsUnique()
            .HasFilter("idempotency_key IS NOT NULL")
            .HasDatabaseName("ix_wallet_ledger_entries_wallet_id_idempotency_key");

        builder.HasOne<Wallet>().WithMany().HasForeignKey(e => e.WalletId);
    }
}
