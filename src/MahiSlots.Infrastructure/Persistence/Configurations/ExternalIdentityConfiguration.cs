using MahiSlots.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MahiSlots.Infrastructure.Persistence.Configurations;

public sealed class ExternalIdentityConfiguration : IEntityTypeConfiguration<ExternalIdentity>
{
    public void Configure(EntityTypeBuilder<ExternalIdentity> builder)
    {
        builder.ToTable("external_identities");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("external_identity_id");
        builder.Property(e => e.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(e => e.Provider).HasColumnName("provider").HasMaxLength(64).IsRequired();
        builder.Property(e => e.ProviderSubject).HasColumnName("provider_subject").HasMaxLength(256).IsRequired();
        builder.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasIndex(e => new { e.Provider, e.ProviderSubject }).IsUnique();
        builder.HasOne<User>().WithMany().HasForeignKey(e => e.UserId);
    }
}
