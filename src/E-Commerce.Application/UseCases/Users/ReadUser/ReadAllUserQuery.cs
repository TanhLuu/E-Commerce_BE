using MediatR;
using E_Commerce.Application.Models.Users.ReadAllUser;

namespace E_Commerce.Application.UseCases.Users.ReadAllUser;

public class ReadAllUserQuery : IRequest<List<ReadAllUserResponse>>
{
    public Guid RequesterId { get; }
    public string RequesterRole { get; }

    public ReadAllUserQuery(Guid requesterId, string requesterRole)
    {
        RequesterId = requesterId;
        RequesterRole = requesterRole;
    }
}
