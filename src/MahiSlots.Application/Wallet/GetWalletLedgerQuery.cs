using MahiSlots.Core.Interfaces;
using MediatR;

namespace MahiSlots.Application.Wallet;

public sealed record GetWalletLedgerQuery(
    Guid UserId,
    DateTime? Before,
    int Limit = 20) : IRequest<WalletLedgerResult>;

public sealed record LedgerItem(
    Guid LedgerEntryId,
    string EventType,
    long Amount,
    long BalanceBefore,
    long BalanceAfter,
    Guid? SpinId,
    DateTime CreatedAt);

public sealed record WalletLedgerResult(IReadOnlyList<LedgerItem> Items, bool HasMore);

public sealed class GetWalletLedgerHandler : IRequestHandler<GetWalletLedgerQuery, WalletLedgerResult>
{
    private readonly IWalletRepository _walletRepository;

    public GetWalletLedgerHandler(IWalletRepository walletRepository)
        => _walletRepository = walletRepository;

    public async Task<WalletLedgerResult> Handle(GetWalletLedgerQuery request, CancellationToken ct)
    {
        var wallet = await _walletRepository.GetByUserIdAsync(request.UserId, ct)
            ?? throw new InvalidOperationException("Wallet not found.");

        var limit = Math.Clamp(request.Limit, 1, 100);
        var entries = await _walletRepository.GetLedgerEntriesAsync(wallet.Id, request.Before, limit + 1, ct);

        var hasMore = entries.Count > limit;
        var items = entries.Take(limit).Select(e => new LedgerItem(
            e.Id, e.EventType.ToString(), e.Amount,
            e.BalanceBefore, e.BalanceAfter, e.SpinId, e.CreatedAt
        )).ToList();

        return new WalletLedgerResult(items, hasMore);
    }
}
