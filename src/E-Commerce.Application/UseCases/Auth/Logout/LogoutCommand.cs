using MediatR;

namespace E_Commerce.Application.UseCases.Auth.Logout;

public class LogoutCommand : IRequest
{
    public string RefreshToken { get; }

    public LogoutCommand(string refreshToken)
    {
        RefreshToken = refreshToken;
    }
}
