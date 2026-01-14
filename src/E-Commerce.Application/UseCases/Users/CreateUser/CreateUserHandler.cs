using MediatR;
using System.Security.Cryptography;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Users.CreateUser;

public class CreateUserHandler : IRequestHandler<CreateUserCommand>
{
    private readonly IUserRepository _userRepo;
    private readonly IEmailService _emailService;

    public CreateUserHandler(
        IUserRepository userRepo,
        IEmailService emailService)
    {
        _userRepo = userRepo;
        _emailService = emailService;
    }

    public async Task Handle(
        CreateUserCommand request,
        CancellationToken ct)
    {
        // =====================================================
        // CHECK DUPLICATE EMAIL
        // =====================================================
        var exists = await _userRepo
            .GetByEmailWithoutDecryptAsync(request.Email, ct);

        if (exists != null)
            throw new InvalidOperationException("Email đã tồn tại");

        // =====================================================
        // DETERMINE ROLE
        // =====================================================
        string role;

        if (request.CreatorUserId == null)
        {
            role = UserRole.Customer.ToString();
        }
        else
        {
            var creator = await _userRepo
            .GetByIdAsync(request.CreatorUserId.Value, ct)
            ?? throw new UnauthorizedAccessException();

            if (!string.Equals(
                    creator.Role,
                    UserRole.Admin.ToString(),
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException(
                    "Bạn không có quyền tạo tài khoản");
            }

            role = UserRole.Staff.ToString();

        }

        // =====================================================
        // GENERATE PASSWORD (SECURE)
        // =====================================================
        var rawPassword = GeneratePassword(12);
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(rawPassword);

        // =====================================================
        // CREATE USER
        // =====================================================
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            Password = hashedPassword,
            FullName = request.FullName,
            Role = role,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _userRepo.AddAsync(user, ct);
        await _userRepo.SaveChangesAsync(ct);

        // =====================================================
        // SEND EMAIL
        // =====================================================
        await _emailService.SendAsync(
            request.Email,
            "Tài khoản E-Commerce của bạn",
            $"""
            Xin chào {request.FullName},

            Tài khoản của bạn đã được tạo thành công.

            Thông tin đăng nhập:
            - Email: {request.Email}
            - Mật khẩu tạm thời: {rawPassword}

            Vui lòng đăng nhập và đổi mật khẩu ngay.

            --
            E-Commerce System
            """
        );
    }

    // =====================================================
    // PASSWORD GENERATOR
    // =====================================================
    private static string GeneratePassword(int length)
    {
        const string chars =
            "ABCDEFGHJKLMNPQRSTUVWXYZ" +
            "abcdefghijkmnopqrstuvwxyz" +
            "23456789!@#$%";

        var bytes = RandomNumberGenerator.GetBytes(length);
        var result = new char[length];

        for (int i = 0; i < length; i++)
            result[i] = chars[bytes[i] % chars.Length];

        return new string(result);
    }
}
