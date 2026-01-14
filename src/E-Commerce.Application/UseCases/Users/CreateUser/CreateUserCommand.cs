using MediatR;

namespace E_Commerce.Application.UseCases.Users.CreateUser;

public class CreateUserCommand : IRequest
{
    public Guid? CreatorUserId { get; }
    public string Email { get; }
    public string FullName { get; }

    public CreateUserCommand(
        Guid? creatorUserId,
        string email,
        string fullName)
    {
        CreatorUserId = creatorUserId;
        Email = email;
        FullName = fullName;
    }
}
