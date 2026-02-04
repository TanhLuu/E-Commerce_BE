using E_Commerce.Application.Interfaces;
using E_Commerce.Application.Services;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Presentation.SignalR;

/// <summary>
/// Adapter: dùng OnlineUserTracker
/// để cung cấp danh sách staff/admin đang online
/// </summary>
public class OnlineStaffProvider : IOnlineStaffProvider
{
    private readonly OnlineUserTracker _onlineUserTracker;
    private readonly IUserRepository _userRepository;

    public OnlineStaffProvider(
        OnlineUserTracker onlineUserTracker,
        IUserRepository userRepository)
    {
        _onlineUserTracker = onlineUserTracker;
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<Guid>> GetOnlineStaffAndAdminIdsAsync()
    {
        var onlineUserIds = _onlineUserTracker.GetOnlineUserIds();

        var result = new List<Guid>();

        foreach (var userId in onlineUserIds)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null) continue;

            // 🔥 Chỉ Staff / Admin
            if (string.Equals(user.Role, "Staff", StringComparison.OrdinalIgnoreCase)
            || string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                result.Add(userId);
            }

        }

        return result;
    }
}
