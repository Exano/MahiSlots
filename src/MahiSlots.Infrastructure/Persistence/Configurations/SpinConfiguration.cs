using MahiSlots.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MahiSlots.Infrastructure.Persistence.Configurations;

public sealed class SpinConfiguration : IEntityTypeConfiguration<Spin>
{
    public void Configure(EntityTypeBuilder<Spin> builder)
    {
        builder.ToTable("spins");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("spin_id");
        builder.Property(s => s.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(s => s.MachineId).HasColumnName("machine_id").HasMaxLength(64).IsRequired();
        builder.Property(s => s.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(s => s.WagerAmount).HasColumnName("wager_amount").IsRequired();
        builder.Property(s => s.TotalWinAmount).HasColumnName("total_win_amount").IsRequired();
        builder.Property(s => s.GameConfigVersion).HasColumnName("game_config_version").HasMaxLength(32).IsRequired();
        builder.Property(s => s.FinalGridPayload).HasColumnName("final_grid_payload").HasColumnType("jsonb");
        builder.Property(s => s.WinningPaylinesPayload).HasColumnName("winning_paylines_payload").HasColumnType("jsonb");
        builder.Property(s => s.IdempotencyKey).HasColumnName("idempotency_key").HasMaxLength(256).IsRequired();
        builder.Property(s => s.FreeSpinsAwarded).HasColumnName("free_spins_awarded").IsRequired();
        builder.Property(s => s.RemainingFreeSpins).HasColumnName("remaining_free_spins").IsRequired();
        builder.Property(s => s.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasIndex(s => new { s.UserId, s.IdempotencyKey }).IsUnique();
        builder.HasIndex(s => new { s.UserId, s.CreatedAt })
            .IsDescending(false, true)
            .HasDatabaseName("ix_spins_user_id_created_at_desc");

        builder.HasOne<User>().WithMany().HasForeignKey(s => s.UserId);
    }
}
