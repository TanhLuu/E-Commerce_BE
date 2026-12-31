using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Identity;
using E_Commerce.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Infrastructure.Seed;

public static class DbSeeder
{
    private const int MinimumPasswordLength = 12;

    /// <summary>
    /// Creates the first administrator from configuration (SeedAdmin:Email, SeedAdmin:Password).
    /// Nothing is created when they are not set, so there is never a well-known default account.
    /// </summary>
    public static async Task SeedAdminAsync(
        AppDbContext db,
        string? email,
        string? password,
        ILogger logger)
    {
        if (await db.Users.AnyAsync(u => u.Role == "Admin"))
            return;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning(
                "There is no administrator yet. Set SeedAdmin:Email and SeedAdmin:Password to create one.");
            return;
        }

        if (password.Length < MinimumPasswordLength)
            throw new InvalidOperationException(
                $"SeedAdmin:Password must have at least {MinimumPasswordLength} characters.");

        db.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Email = EncryptionHelper.EncryptDeterministic(email),
            Password = BCrypt.Net.BCrypt.HashPassword(password),
            FullName = EncryptionHelper.Encrypt("System Administrator"),
            Role = "Admin",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
        logger.LogInformation("Administrator account created.");
    }
}
