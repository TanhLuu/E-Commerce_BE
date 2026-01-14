using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Identity;
using E_Commerce.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Infrastructure.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(
        AppDbContext db,
        ILogger logger)
    {
        // Ensure database is migrated
        await db.Database.MigrateAsync();

        await SeedAdminUserAsync(db, logger);
    }

    private static async Task SeedAdminUserAsync(
        AppDbContext db,
        ILogger logger)
    {
        const string adminEmailPlain = "admin@system.com";
        const string adminPasswordPlain = "Admin987123@";

        // Deterministic encryption for lookup
        var encryptedEmail =
            EncryptionHelper.EncryptDeterministic(adminEmailPlain);

        var exists = await db.Users
            .AnyAsync(u => u.Email == encryptedEmail);

        if (exists)
        {
            logger.LogInformation("Admin account already exists. Skipping seed.");
            return;
        }

        logger.LogInformation("Seeding default admin account...");

        var admin = new User
        {
            Id = Guid.NewGuid(),

            Email = encryptedEmail,
            Password = BCrypt.Net.BCrypt.HashPassword(adminPasswordPlain),

            FullName = EncryptionHelper.Encrypt("System Administrator"),
            Role = "Admin",

            IsActive = true, 

            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        db.Users.Add(admin);
        await db.SaveChangesAsync();

        logger.LogInformation("Admin account created successfully.");
    }
}
