using MediatR;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Domain.Enums;

namespace E_Commerce.Application.UseCases.Users.ToggleActive;

public class ToggleUserActiveHandler
    : IRequestHandler<ToggleUserActiveCommand>
{
    private readonly IUserRepository _userRepo;

    public ToggleUserActiveHandler(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    public async Task Handle(
        ToggleUserActiveCommand request,
        CancellationToken ct)
    {
        // =============================
        // CHECK ADMIN
        // =============================
        var admin = await _userRepo
            .GetByIdWithoutDecryptAsync(request.AdminId, ct)
            ?? throw new UnauthorizedAccessException();

        if (admin.Role != UserRole.Admin.ToString())
            throw new UnauthorizedAccessException("Chỉ Admin mới được thao tác");

        // ❌ KHÔNG ĐƯỢC KHÓA CHÍNH MÌNH
        if (request.AdminId == request.TargetUserId)
            throw new InvalidOperationException(
                "Không thể thay đổi trạng thái chính mình");

        // =============================
        // TARGET USER
        // =============================
        var target = await _userRepo
            .GetByIdWithoutDecryptAsync(request.TargetUserId, ct)
            ?? throw new InvalidOperationException("User không tồn tại");

        // ❌ ADMIN KHÔNG KHÓA ADMIN KHÁC (OPTIONAL – KHUYẾN NGHỊ)
        if (target.Role == UserRole.Admin.ToString())
            throw new InvalidOperationException(
                "Không thể thay đổi trạng thái Admin");

        // =============================
        // UPDATE
        // =============================
        target.IsActive = request.IsActive;
        target.UpdatedAt = DateTime.UtcNow;

        _userRepo.UpdateV1(target);
        await _userRepo.SaveChangesAsync(ct);
    }
}
