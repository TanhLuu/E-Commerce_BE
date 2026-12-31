using E_Commerce.Domain.Enums;

namespace E_Commerce.Domain.Entities;

public static class ConversationAccess
{
    /// <summary>
    /// The customer who opened the conversation, the staff member it is assigned to,
    /// and administrators may read it.
    /// </summary>
    public static bool CanBeReadBy(this Conversation conversation, Guid userId, string? role)
        => conversation.CustomerId == userId
           || conversation.AssignedStaffId == userId
           || role == UserRole.Admin.ToString();
}
