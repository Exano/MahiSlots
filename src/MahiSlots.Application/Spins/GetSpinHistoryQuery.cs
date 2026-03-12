using MahiSlots.Core.Interfaces;
using MediatR;

namespace MahiSlots.Application.Spins;

public sealed record GetSpinHistoryQuery(
    Guid UserId,
    DateTime? Before,
    int Limit = 20) : IRequest<SpinHistoryResult>;

public sealed record SpinHistoryItem(
    Guid SpinId,
    string MachineId,
    string Status,
    long WagerAmount,
    long TotalWinAmount,
    int FreeSpinsAwarded,
    string GameConfigVersion,
    DateTime CreatedAt);

public sealed record SpinHistoryResult(IReadOnlyList<SpinHistoryItem> Items, bool HasMore);

public sealed class GetSpinHistoryHandler : IRequestHandler<GetSpinHistoryQuery, SpinHistoryResult>
{
    private readonly ISpinRepository _spinRepository;

    public GetSpinHistoryHandler(ISpinRepository spinRepository) => _spinRepository = spinRepository;

    public async Task<SpinHistoryResult> Handle(GetSpinHistoryQuery request, CancellationToken ct)
    {
        var limit = Math.Clamp(request.Limit, 1, 100);
        var spins = await _spinRepository.GetHistoryAsync(request.UserId, request.Before, limit + 1, ct);

        var hasMore = spins.Count > limit;
        var items = spins.Take(limit).Select(s => new SpinHistoryItem(
            s.Id, s.MachineId, s.Status.ToString(), s.WagerAmount,
            s.TotalWinAmount, s.FreeSpinsAwarded, s.GameConfigVersion, s.CreatedAt
        )).ToList();

        return new SpinHistoryResult(items, hasMore);
    }
}
