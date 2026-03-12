using MahiSlots.Core.Entities;
using MahiSlots.Core.Enums;
using MahiSlots.Core.Interfaces;
using MediatR;

namespace MahiSlots.Application.Admin;

public sealed record AdjustWalletCommand(
    Guid AdminUserId,
    Guid TargetUserId,
    long Amount,
    string Reason) : IRequest<AdjustWalletResult>;

public sealed record AdjustWalletResult(
    Guid AdjustmentId,
    long NewBalance,
    long Amount);

public sealed class AdjustWalletHandler : IRequestHandler<AdjustWalletCommand, AdjustWalletResult>
{
    private readonly IWalletRepository _walletRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AdjustWalletHandler(
        IWalletRepository walletRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _walletRepository = walletRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AdjustWalletResult> Handle(AdjustWalletCommand request, CancellationToken ct)
    {
        // Verify admin role
        var admin = await _userRepository.GetByIdAsync(request.AdminUserId, ct)
            ?? throw new InvalidOperationException("Admin user not found.");

        if (admin.Role != UserRole.Admin)
            throw new UnauthorizedAccessException("Only admin users can adjust wallets.");

        // Lock target wallet
        var wallet = await _walletRepository.GetByUserIdForUpdateAsync(request.TargetUserId, ct)
            ?? throw new InvalidOperationException("Target wallet not found.");

        // Create audit record
        var adjustment = AdminAdjustment.Create(request.AdminUserId, wallet.Id, request.Amount, request.Reason);

        // Apply credit or debit
        WalletLedgerEntry ledgerEntry;
        if (request.Amount > 0)
        {
            ledgerEntry = wallet.Credit(
                request.Amount,
                LedgerEventType.AdminAdjustmentPlus,
                adminAdjustmentId: adjustment.Id);
        }
        else
        {
            ledgerEntry = wallet.Debit(
                Math.Abs(request.Amount),
                LedgerEventType.AdminAdjustmentMinus,
                adminAdjustmentId: adjustment.Id);
        }

        await _walletRepository.AddLedgerEntryAsync(ledgerEntry, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new AdjustWalletResult(adjustment.Id, wallet.CurrentBalance, request.Amount);
    }
}
