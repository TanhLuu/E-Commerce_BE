namespace E_Commerce.Application.Interfaces;

/// <summary>
/// Abstraction để Application layer biết
/// staff/admin nào đang ONLINE
/// </summary>
public interface IOnlineStaffProvider
{
    Task<IEnumerable<Guid>> GetOnlineStaffAndAdminIdsAsync();
}
