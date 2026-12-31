using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Interfaces;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetListUser();

    /// <summary>
    /// Gets ACTIVE user by email (decrypt data).
    /// </summary>
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);

    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task AddAsync(User user, CancellationToken ct = default);

    Task<int> SaveChangesAsync(CancellationToken ct = default);

    void Update(User user);

    void Remove(User user);

    Task<List<User>> GetUsersByRoleAsync(string role, CancellationToken ct = default);

    void UpdateV1(User user);

    Task<User?> GetByIdWithoutDecryptAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Gets ACTIVE user by email without decrypt.
    /// </summary>
    /// <summary>Also counts deactivated accounts, because emails are unique in the database.</summary>
    Task<bool> EmailExistsAsync(string email, Guid? exceptUserId = null, CancellationToken ct = default);

    Task<User?> GetByEmailWithoutDecryptAsync(string email, CancellationToken ct = default);

    void UpdatePasswordOnly(User user);

    /// <summary>
    /// Soft deactivate user
    /// </summary>
    void Deactivate(User user);

    /// <summary>
    /// Reactivate user
    /// </summary>
    void Activate(User user);
}
