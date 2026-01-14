using MediatR;
using E_Commerce.Application.Models.Users.ReadAllUser;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Users.ReadAllUser;

public class ReadAllUserHandler
    : IRequestHandler<ReadAllUserQuery, List<ReadAllUserResponse>>
{
    private readonly IUserRepository _userRepo;

    public ReadAllUserHandler(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    public async Task<List<ReadAllUserResponse>> Handle(
        ReadAllUserQuery request,
        CancellationToken ct)
    {
        IEnumerable<Domain.Entities.User> users;

        if (request.RequesterRole == UserRole.Admin.ToString())
        {
            // ADMIN XEM TẤT CẢ
            users = await _userRepo.GetListUser();
        }
        else if (request.RequesterRole == UserRole.Staff.ToString())
        {
            // STAFF CHỈ XEM CUSTOMER
            users = await _userRepo.GetUsersByRoleAsync(
                UserRole.Customer.ToString(),
                ct);
        }
        else
        {
            throw new UnauthorizedAccessException(
                "Bạn không có quyền xem danh sách người dùng");
        }

        return users.Select(u => new ReadAllUserResponse
        {
            Id = u.Id,
            Email = u.Email,
            FullName = u.FullName,
            Role = u.Role,
            IsActive = u.IsActive,
            CreatedAt = u.CreatedAt
        }).ToList();
    }
}
