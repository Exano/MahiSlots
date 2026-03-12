using MahiSlots.Core.Interfaces;
using MediatR;

namespace MahiSlots.Application.Wallet;

public sealed record TopOffWalletCommand(Guid UserId, string IdempotencyKey) : IRequest<TopOffResult>;

public sealed record TopOffResult(long NewBalance, long AmountAdded);

public sealed class TopOffWalletHandler : IRequestHandler<TopOffWalletCommand, TopOffResult>
{
    private readonly IWalletRepository _walletRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TopOffWalletHandler(IWalletRepository walletRepository, IUnitOfWork unitOfWork)
    {
        _walletRepository = walletRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<TopOffResult> Handle(TopOffWalletCommand request, CancellationToken ct)
    {
        // Pessimistic lock to prevent concurrent top-off race conditions
        var wallet = await _walletRepository.GetByUserIdForUpdateAsync(request.UserId, ct)
            ?? throw new InvalidOperationException("Wallet not found.");

        // Idempotency check: if this key was already used, return current state
        if (await _walletRepository.HasLedgerEntryWithIdempotencyKeyAsync(
                wallet.Id, request.IdempotencyKey, ct))
        {
            return new TopOffResult(wallet.CurrentBalance, 0);
        }

        var ledgerEntry = wallet.TopOff(request.IdempotencyKey);
        await _walletRepository.AddLedgerEntryAsync(ledgerEntry, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new TopOffResult(wallet.CurrentBalance, ledgerEntry.Amount);
    }
}
