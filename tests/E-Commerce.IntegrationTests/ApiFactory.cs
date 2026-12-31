using System.Net.Http.Headers;
using System.Net.Http.Json;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using E_Commerce.Infrastructure.Jobs;
using E_Commerce.Infrastructure.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Testcontainers.PostgreSql;
using Xunit;

namespace E_Commerce.IntegrationTests;

/// <summary>Runs the real API against a throwaway PostgreSQL container.</summary>
public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string AdminEmail = "root@test.local";
    public const string Password = "Test-password-123";
    public const string PayOSChecksumKey = "test-checksum-key";

    private readonly PostgreSqlContainer _postgres =
        new PostgreSqlBuilder("postgres:16-alpine").Build();

    public FakePaymentGateway Gateway { get; } = new();
    public FakeEmailService Emails { get; } = new();

    public Task InitializeAsync() => _postgres.StartAsync();

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", _postgres.GetConnectionString());
        builder.UseSetting("Security:EncryptionKey", Convert.ToBase64String(new byte[32]));
        builder.UseSetting("Jwt:SecretKey", "integration-tests-only-0123456789abcdef");
        builder.UseSetting("SeedAdmin:Email", AdminEmail);
        builder.UseSetting("SeedAdmin:Password", Password);
        builder.UseSetting("PayOS:ClientId", "test");
        builder.UseSetting("PayOS:ApiKey", "test");
        builder.UseSetting("PayOS:ChecksumKey", PayOSChecksumKey);
        builder.UseSetting("RateLimiting:AuthPerMinute", "1000");

        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IPaymentGateway>(Gateway);
            services.AddSingleton<IEmailService>(Emails);

            // Tests trigger the cleanup themselves instead of racing the background timer.
            services.Remove(services.Single(x =>
                x.ServiceType == typeof(IHostedService) &&
                x.ImplementationType == typeof(PaymentCleanupService)));
            services.AddSingleton<PaymentCleanupService>();
        });
    }

    public async Task<T> QueryAsync<T>(Func<AppDbContext, Task<T>> query)
    {
        using var scope = Services.CreateScope();
        return await query(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    public async Task<TestUser> CreateUserAsync(string role = "Customer")
    {
        var email = $"{Guid.NewGuid():N}@test.local";
        var id = Guid.NewGuid();

        await QueryAsync(async db =>
        {
            db.Users.Add(new User
            {
                Id = id,
                Email = EncryptionHelper.EncryptDeterministic(email),
                FullName = EncryptionHelper.Encrypt("Test User"),
                Password = BCrypt.Net.BCrypt.HashPassword(Password, workFactor: 4),
                Role = role,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            return await db.SaveChangesAsync();
        });

        return await LoginAsync(id, email);
    }

    public async Task<TestUser> LoginAsync(Guid id, string email, string password = Password)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        response.EnsureSuccessStatusCode();

        var tokens = (await response.Content.ReadFromJsonAsync<Tokens>())!;
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tokens.AccessToken);

        return new TestUser(id, email, client, tokens);
    }

    public async Task<Guid> CreateProductAsync(int stock)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Product",
            Price = 100_000,
            Stock = stock,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Category = new Category { Id = Guid.NewGuid(), Name = $"Category {Guid.NewGuid():N}" }
        };

        await QueryAsync(async db =>
        {
            db.Products.Add(product);
            return await db.SaveChangesAsync();
        });

        return product.Id;
    }

    public async Task<int> GetStockAsync(Guid productId)
        => await QueryAsync(async db => (await db.Products.FindAsync(productId))!.Stock);

    public async Task<OrderStatus> GetOrderStatusAsync(Guid orderId)
        => await QueryAsync(async db => (await db.Orders.FindAsync(orderId))!.Status);
}

public record Tokens(string AccessToken, string RefreshToken);

public record TestUser(Guid Id, string Email, HttpClient Client, Tokens Tokens)
{
    public async Task<Guid> OrderAsync(Guid productId, int quantity)
    {
        (await Client.PostAsJsonAsync("/api/cart/items", new { productId, quantity }))
            .EnsureSuccessStatusCode();

        var response = await CheckoutAsync();
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CheckoutResult>())!.OrderId;
    }

    public Task<HttpResponseMessage> CheckoutAsync()
        => Client.PostAsJsonAsync("/api/orders/checkout", new
        {
            address = "1 Test Street",
            phoneNumber = "0900000000",
            paymentMethod = 1
        });

    private record CheckoutResult(Guid OrderId);
}

public class FakePaymentGateway : IPaymentGateway
{
    private readonly Dictionary<long, PaymentLinkState> _links = new();

    public Task<(string checkoutUrl, string qrCode)> CreatePaymentAsync(
        long orderCode, decimal amount, string description, DateTime expiresAtUtc)
    {
        _links[orderCode] = PaymentLinkState.Pending;
        return Task.FromResult(($"https://pay.test/{orderCode}", "qr"));
    }

    public Task<PaymentLinkState> GetStateAsync(long orderCode)
        => Task.FromResult(_links[orderCode]);

    public Task CancelAsync(long orderCode, string reason)
    {
        _links[orderCode] = PaymentLinkState.Closed;
        return Task.CompletedTask;
    }

    public void Pay(long orderCode) => _links[orderCode] = PaymentLinkState.Paid;
}

public class FakeEmailService : IEmailService
{
    public bool Fail { get; set; }
    public List<(string To, string Body)> Sent { get; } = new();

    public Task SendAsync(string to, string subject, string body)
    {
        if (Fail)
            throw new InvalidOperationException("SMTP is down");

        Sent.Add((to, body));
        return Task.CompletedTask;
    }
}
