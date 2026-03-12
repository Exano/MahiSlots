using MahiSlots.Core.Entities;
using MahiSlots.Core.Interfaces;
using MahiSlots.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace MahiSlots.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext, IUnitOfWork
{
    public DbSet<User> Users => Set<User>();
    public DbSet<ExternalIdentity> ExternalIdentities => Set<ExternalIdentity>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<WalletLedgerEntry> WalletLedgerEntries => Set<WalletLedgerEntry>();
    public DbSet<Spin> Spins => Set<Spin>();
    public DbSet<GameConfigVersion> GameConfigVersions => Set<GameConfigVersion>();
    public DbSet<JackpotPool> JackpotPool => Set<JackpotPool>();
    public DbSet<AdminAdjustment> AdminAdjustments => Set<AdminAdjustment>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
