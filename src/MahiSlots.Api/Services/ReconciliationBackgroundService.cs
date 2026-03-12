using MahiSlots.Application.Reconciliation;

namespace MahiSlots.Api.Services;

public sealed class ReconciliationBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReconciliationBackgroundService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromHours(1);

    public ReconciliationBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<ReconciliationBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(_interval, stoppingToken);

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<ReconciliationService>();
                var result = await service.ReconcileAsync(stoppingToken);

                if (result.MismatchCount > 0)
                {
                    _logger.LogWarning(
                        "Reconciliation found {MismatchCount} mismatches out of {TotalWallets} wallets",
                        result.MismatchCount, result.TotalWallets);

                    foreach (var m in result.Mismatches)
                    {
                        _logger.LogWarning(
                            "Wallet {WalletId} (User {UserId}): snapshot={Snapshot}, ledger={LedgerSum}, discrepancy={Discrepancy}",
                            m.WalletId, m.UserId, m.SnapshotBalance, m.LedgerSum, m.Discrepancy);
                    }
                }
                else
                {
                    _logger.LogInformation(
                        "Reconciliation passed: {TotalWallets} wallets all consistent",
                        result.TotalWallets);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Reconciliation run failed");
            }
        }
    }
}
