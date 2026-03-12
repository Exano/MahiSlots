using MahiSlots.Core.Interfaces;
using MediatR;

namespace MahiSlots.Application.Users;

public sealed record GetCurrentUserQuery(Guid UserId) : IRequest<CurrentUserResult>;

public sealed record CurrentUserResult(
    Guid UserId,
    string DisplayName,
    string Role,
    long WalletBalance,
    bool CanTopOff);

public sealed class GetCurrentUserHandler : IRequestHandler<GetCurrentUserQuery, CurrentUserResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IWalletRepository _walletRepository;

    public GetCurrentUserHandler(IUserRepository userRepository, IWalletRepository walletRepository)
    {
        _userRepository = userRepository;
        _walletRepository = walletRepository;
    }

    public async Task<CurrentUserResult> Handle(GetCurrentUserQuery request, CancellationToken ct)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, ct)
            ?? throw new InvalidOperationException("User not found.");

        var wallet = await _walletRepository.GetByUserIdAsync(request.UserId, ct)
            ?? throw new InvalidOperationException("Wallet not found.");

        return new CurrentUserResult(
            user.Id,
            user.DisplayName,
            user.Role.ToString(),
            wallet.CurrentBalance,
            wallet.CanTopOff());
    }
}
