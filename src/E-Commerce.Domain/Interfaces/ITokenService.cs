using System.Security.Claims;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();

    ClaimsPrincipal? ValidateToken(string token, bool validateLifetime = true);

    int GetAccessTokenExpirationMinutes();
    int GetRefreshTokenExpirationDays();
}
