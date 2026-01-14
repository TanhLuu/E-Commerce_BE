namespace E_Commerce.Application.Models.Users.CreateUser;

public class CreateUserRequest
{
    public string Email { get; set; } = null!;
    public string FullName { get; set; } = null!;
}
