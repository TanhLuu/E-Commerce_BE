using MediatR;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Domain.Enums;

namespace E_Commerce.Application.UseCases.Users.UpdateUser;

public class UpdateProfileHandler
    : IRequestHandler<UpdateProfileCommand>
{
    private readonly IUserRepository _userRepo;

    public UpdateProfileHandler(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    public async Task Handle(
        UpdateProfileCommand request,
        CancellationToken ct)
    {
        // ❌ ADMIN KHÔNG ĐƯỢC SỬA PROFILE
        if (request.Role == UserRole.Admin.ToString())
            throw new UnauthorizedAccessException(
                "Admin không được phép sửa thông tin cá nhân");

        var user = await _userRepo
            .GetByIdWithoutDecryptAsync(request.UserId, ct)
            ?? throw new UnauthorizedAccessException("User không tồn tại");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("Tài khoản đã bị khóa");

        // =============================
        // UPDATE CHỈ NHỮNG FIELD KHÔNG NULL
        // =============================
        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            var exists = await _userRepo
                .GetByEmailWithoutDecryptAsync(request.Email, ct);

            if (exists != null && exists.Id != user.Id)
                throw new InvalidOperationException("Email đã tồn tại");

            user.Email = request.Email;
        }

        if (!string.IsNullOrWhiteSpace(request.FullName))
        {
            user.FullName = request.FullName;
        }

        user.UpdatedAt = DateTime.UtcNow;

        _userRepo.Update(user);
        await _userRepo.SaveChangesAsync(ct);
    }
}
