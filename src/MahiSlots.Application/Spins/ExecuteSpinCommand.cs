using System.Security.Cryptography;
using MahiSlots.Core.Entities;
using MahiSlots.Core.Enums;
using MahiSlots.Core.Exceptions;
using MahiSlots.Core.GameMath;
using MahiSlots.Core.Interfaces;
using MediatR;

namespace MahiSlots.Application.Spins;

public sealed record ExecuteSpinCommand(
    Guid UserId,
    string MachineId,
    long WagerAmount,
    string IdempotencyKey) : IRequest<SpinResultDto>;

public sealed record SpinResultDto(
    Guid SpinId,
    string Status,
    long WalletBalance,
    long WagerAmount,
    long TotalWinAmount,
    int FreeSpinsAwarded,
    int RemainingFreeSpins,
    string GameConfigVersion,
    SymbolType[][]? Grid,
    IReadOnlyList<PaylineResult>? WinningPaylines,
    long JackpotSnapshot);

public sealed class ExecuteSpinHandler : IRequestHandler<ExecuteSpinCommand, SpinResultDto>
{
    private readonly ISpinRepository _spinRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ExecuteSpinHandler(
        ISpinRepository spinRepository,
        IWalletRepository walletRepository,
        IUnitOfWork unitOfWork)
    {
        _spinRepository = spinRepository;
        _walletRepository = walletRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<SpinResultDto> Handle(ExecuteSpinCommand request, CancellationToken ct)
    {
        // Idempotency check (fast path before acquiring lock)
        var existingSpin = await _spinRepository.GetByIdempotencyKeyAsync(
            request.UserId, request.IdempotencyKey, ct);

        if (existingSpin is not null)
        {
            // Return cached result with current wallet balance
            var currentWallet = await _walletRepository.GetByUserIdAsync(request.UserId, ct);
            return MapToDto(existingSpin, currentWallet?.CurrentBalance ?? 0, 0);
        }

        // Pessimistic lock on wallet to prevent concurrent balance manipulation
        var wallet = await _walletRepository.GetByUserIdForUpdateAsync(request.UserId, ct)
            ?? throw new InvalidOperationException("Wallet not found.");

        // Validate balance under lock
        if (wallet.CurrentBalance < request.WagerAmount)
            throw new DomainException("INSUFFICIENT_BALANCE", "Balance is below required wager amount.");

        // Create spin
        var spin = Spin.Create(request.UserId, request.MachineId, request.WagerAmount, request.IdempotencyKey);
        await _spinRepository.AddAsync(spin, ct);

        // Debit wallet (PENDING → WAGER_POSTED)
        var debitEntry = wallet.Debit(request.WagerAmount, LedgerEventType.SpinBet, spin.Id);
        await _walletRepository.AddLedgerEntryAsync(debitEntry, ct);
        spin.PostWager();

        // Resolve outcome with cryptographic RNG
        var config = GameConfig.CreateDefault();
        var seed = RandomNumberGenerator.GetInt32(int.MaxValue);
        var rng = new Random(seed);
        var outcome = OutcomeResolver.Resolve(config, request.WagerAmount, rng);

        // Credit wallet if win
        if (outcome.TotalWinAmount > 0)
        {
            var creditEntry = wallet.Credit(outcome.TotalWinAmount, LedgerEventType.SpinWin, spin.Id);
            await _walletRepository.AddLedgerEntryAsync(creditEntry, ct);
        }

        // Resolve spin
        spin.Resolve(outcome);

        // Persist everything in one transaction
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToDto(spin, wallet.CurrentBalance, 0);
    }

    private static SpinResultDto MapToDto(Spin spin, long walletBalance, long jackpotSnapshot)
    {
        SymbolType[][]? grid = null;
        IReadOnlyList<PaylineResult>? paylines = null;
        var jsonOptions = new System.Text.Json.JsonSerializerOptions
        {
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
        };

        try
        {
            if (spin.FinalGridPayload is not null)
                grid = System.Text.Json.JsonSerializer.Deserialize<SymbolType[][]>(spin.FinalGridPayload, jsonOptions);
            if (spin.WinningPaylinesPayload is not null)
                paylines = System.Text.Json.JsonSerializer.Deserialize<PaylineResult[]>(spin.WinningPaylinesPayload, jsonOptions);
        }
        catch (System.Text.Json.JsonException)
        {
            // Corrupted payload — return null grid/paylines rather than crash
        }

        return new SpinResultDto(
            spin.Id,
            spin.Status.ToString(),
            walletBalance,
            spin.WagerAmount,
            spin.TotalWinAmount,
            spin.FreeSpinsAwarded,
            spin.RemainingFreeSpins,
            spin.GameConfigVersion,
            grid,
            paylines,
            jackpotSnapshot);
    }
}
