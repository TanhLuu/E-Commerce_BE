using MediatR;
using E_Commerce.Application.Models.Auth.RefreshToken;

namespace E_Commerce.Application.UseCases.Auth.RefreshToken;

public class RefreshTokenCommand : IRequest<RefreshTokenResponse>
{
    public string RefreshToken { get; }

    public RefreshTokenCommand(string refreshToken)
    {
        RefreshToken = refreshToken;
    }
}
