using MediatR;
using E_Commerce.Application.Models.Users.ReadMyProfile;

namespace E_Commerce.Application.UseCases.Users.ReadMyProfile;

public class ReadMyProfileQuery : IRequest<ReadMyProfileResponse>
{
    public Guid UserId { get; }

    public ReadMyProfileQuery(Guid userId)
    {
        UserId = userId;
    }
}
