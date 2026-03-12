using MahiSlots.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MahiSlots.Infrastructure.Persistence.Configurations;

public sealed class GameConfigVersionConfiguration : IEntityTypeConfiguration<GameConfigVersion>
{
    public void Configure(EntityTypeBuilder<GameConfigVersion> builder)
    {
        builder.ToTable("game_config_versions");

        builder.HasKey(g => g.Id);
        builder.Property(g => g.Id).HasColumnName("game_config_version_id");
        builder.Property(g => g.Version).HasColumnName("version").HasMaxLength(32).IsRequired();
        builder.Property(g => g.ConfigPayload).HasColumnName("config_payload").HasColumnType("jsonb").IsRequired();
        builder.Property(g => g.IsActive).HasColumnName("is_active").IsRequired();
        builder.Property(g => g.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasIndex(g => g.IsActive)
            .HasFilter("is_active = true")
            .HasDatabaseName("ix_game_config_versions_active");
    }
}
