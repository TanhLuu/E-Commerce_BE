using E_Commerce.Domain.Enums;
using MediatR;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Auth.Logout;

public class LogoutHandler : IRequestHandler<LogoutCommand>
{
    private readonly IAuthTokenRepository _authTokenRepository;

    public LogoutHandler(IAuthTokenRepository authTokenRepository)
    {
        _authTokenRepository = authTokenRepository;
    }

    public async Task Handle(
        LogoutCommand request,
        CancellationToken cancellationToken)
    {
        var token = await _authTokenRepository
            .GetActiveTokenAsync(request.RefreshToken, AuthTokenType.Refresh, cancellationToken);

        if (token == null) return;

        token.IsRevoked = true;
        _authTokenRepository.Update(token);

        await _authTokenRepository.SaveChangeAsync(cancellationToken);
    }
}
