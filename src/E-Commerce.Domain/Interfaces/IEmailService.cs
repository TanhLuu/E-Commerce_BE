namespace E_Commerce.Domain.Interfaces;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string body);
}
