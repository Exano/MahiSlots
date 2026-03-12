using MahiSlots.Core.Entities;
using MahiSlots.Core.Interfaces;
using MediatR;

namespace MahiSlots.Application.Auth;

public sealed record ExchangeGoogleAuthCommand(string IdToken) : IRequest<ExchangeGoogleAuthResult>;

public sealed record ExchangeGoogleAuthResult(Guid SessionId, Guid UserId, string DisplayName);

public sealed class ExchangeGoogleAuthHandler : IRequestHandler<ExchangeGoogleAuthCommand, ExchangeGoogleAuthResult>
{
    private readonly IAuthService _authService;
    private readonly IUserRepository _userRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ExchangeGoogleAuthHandler(
        IAuthService authService,
        IUserRepository userRepository,
        IWalletRepository walletRepository,
        ISessionRepository sessionRepository,
        IUnitOfWork unitOfWork)
    {
        _authService = authService;
        _userRepository = userRepository;
        _walletRepository = walletRepository;
        _sessionRepository = sessionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ExchangeGoogleAuthResult> Handle(ExchangeGoogleAuthCommand request, CancellationToken ct)
    {
        var googleUser = await _authService.ExchangeGoogleCodeAsync(request.IdToken, ct);

        var user = await _userRepository.GetByExternalIdentityAsync("google", googleUser.Subject, ct);

        if (user is null)
        {
            user = User.Create(googleUser.Name);
            await _userRepository.AddAsync(user, ct);

            var identity = ExternalIdentity.Create(user.Id, "google", googleUser.Subject);
            await _userRepository.AddExternalIdentityAsync(identity, ct);

            var wallet = Core.Entities.Wallet.Create(user.Id);
            await _walletRepository.AddAsync(wallet, ct);
        }

        var session = Session.Create(user.Id, TimeSpan.FromDays(7));
        await _sessionRepository.AddAsync(session, ct);

        await _unitOfWork.SaveChangesAsync(ct);

        return new ExchangeGoogleAuthResult(session.Id, user.Id, user.DisplayName);
    }
}
