namespace E_Commerce.Application.Models.Chat.Assignment;

public class AssignStaffResult
{
    public Guid? StaffId { get; set; }
    public bool IsAssigned => StaffId.HasValue;
}
