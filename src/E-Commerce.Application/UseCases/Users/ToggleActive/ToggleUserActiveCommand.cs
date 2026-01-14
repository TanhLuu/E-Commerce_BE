using MediatR;

namespace E_Commerce.Application.UseCases.Users.ToggleActive;

public class ToggleUserActiveCommand : IRequest
{
    public Guid AdminId { get; }
    public Guid TargetUserId { get; }
    public bool IsActive { get; }

    public ToggleUserActiveCommand(
        Guid adminId,
        Guid targetUserId,
        bool isActive)
    {
        AdminId = adminId;
        TargetUserId = targetUserId;
        IsActive = isActive;
    }
}
