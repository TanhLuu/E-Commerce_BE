using E_Commerce.Domain.Enums;
using MediatR;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Auth.ResetPassword;

public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand>
{
    private readonly IUserRepository _userRepo;
    private readonly IAuthTokenRepository _tokenRepo;

    public ResetPasswordHandler(
        IUserRepository userRepo,
        IAuthTokenRepository tokenRepo)
    {
        _userRepo = userRepo;
        _tokenRepo = tokenRepo;
    }

    public async Task Handle(
    ResetPasswordCommand request,
    CancellationToken ct)
    {
        var tokenEntity =
            await _tokenRepo.GetActiveTokenAsync(request.Token, AuthTokenType.PasswordReset, ct);

        if (tokenEntity == null ||
            tokenEntity.RefreshTokenExpiresAt < DateTime.UtcNow)
            throw new BadRequestException("Reset token không hợp lệ");

        var user = tokenEntity.User
            ?? throw new BadRequestException("Reset token không hợp lệ");

        // 🔐 Update password
        user.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        _userRepo.UpdatePasswordOnly(user);

        // 🔥 Revoke reset token
        tokenEntity.IsRevoked = true;
        _tokenRepo.Update(tokenEntity);

        // 🔥 Revoke all sessions
        foreach (var t in user.AuthTokens)
        {
            t.IsRevoked = true;
            _tokenRepo.Update(t);
        }

        await _tokenRepo.SaveChangeAsync(ct);
    }

}
