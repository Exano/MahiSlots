using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MahiSlots.Infrastructure.Persistence.Configurations;

public sealed class JackpotPool
{
    public int Id { get; set; }
    public long CurrentValue { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public sealed class JackpotPoolConfiguration : IEntityTypeConfiguration<JackpotPool>
{
    public void Configure(EntityTypeBuilder<JackpotPool> builder)
    {
        builder.ToTable("jackpot_pool");

        builder.HasKey(j => j.Id);
        builder.Property(j => j.Id).HasColumnName("id");
        builder.Property(j => j.CurrentValue).HasColumnName("current_value").IsRequired();
        builder.Property(j => j.UpdatedAt).HasColumnName("updated_at").IsRequired();
    }
}
