using MediatR;
using E_Commerce.Application.Models.Auth.Login;

namespace E_Commerce.Application.UseCases.Auth.Login;

public class LoginCommand : IRequest<LoginResponse>
{
    public string Email { get; }
    public string Password { get; }

    public LoginCommand(string email, string password)
    {
        Email = email;
        Password = password;
    }
}
