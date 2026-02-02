using E_Commerce.Application;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using E_Commerce.Infrastructure.Jobs;
using E_Commerce.Infrastructure.Repositories;
using E_Commerce.Infrastructure.Security;
using E_Commerce.Infrastructure.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Text;
using System.Security.Claims;
using PayOS;
using Microsoft.Extensions.Options;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Services.Payments;



namespace E_Commerce.Presentation.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAppServices(
            this IServiceCollection services,
            IConfiguration config)
        {
            // =====================================================
            // DATABASE – POSTGRESQL
            // =====================================================
            if (!Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")?.Equals("Testing") ?? true)
            {
                services.AddDbContext<AppDbContext>(options =>
                    options.UseNpgsql(
                        config.GetConnectionString("DefaultConnection"),
                        b => b.MigrationsAssembly("E-Commerce.Infrastructure")
                    ));
            }

            // =====================================================
            // ENCRYPTION
            // =====================================================
            var encryptionKey = config["Security:EncryptionKey"];
            if (string.IsNullOrWhiteSpace(encryptionKey))
                throw new InvalidOperationException("Security:EncryptionKey is not configured.");

            EncryptionHelper.ConfigureKey(encryptionKey);

            // =====================================================
            // JWT SETTINGS
            // =====================================================
            services.Configure<JwtSettings>(
                config.GetSection("Jwt"));

            var jwtSettings = config.GetSection("Jwt").Get<JwtSettings>()
                ?? throw new InvalidOperationException("Jwt settings are not configured.");

            // =====================================================
            // AUTHENTICATION (JWT)
            // =====================================================
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.SecretKey)
            ),

            ClockSkew = TimeSpan.FromSeconds(30),

            NameClaimType = ClaimTypes.NameIdentifier,
            RoleClaimType = "role"
        };
    });
            // =====================================================
            // PAYOS (PAYMENT GATEWAY)
            // =====================================================
            services.Configure<PayOS.PayOSOptions>(
                config.GetSection("PayOS"));

            services.AddSingleton(sp =>
            {
                var options = sp
                    .GetRequiredService<IOptions<PayOS.PayOSOptions>>()
                    .Value;

                if (string.IsNullOrWhiteSpace(options.ClientId) ||
                    string.IsNullOrWhiteSpace(options.ApiKey) ||
                    string.IsNullOrWhiteSpace(options.ChecksumKey))
                {
                    throw new InvalidOperationException(
                        "PayOS configuration is missing.");
                }

                return new PayOSClient(options);
            });

            // Domain abstraction → Infrastructure implementation
            services.AddScoped<IPaymentGateway, PayOSPaymentGateway>();


            services.AddAuthorization();

            // =====================================================
            // REPOSITORIES
            // =====================================================
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAuthTokenRepository, AuthTokenRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICartRepository, CartRepository>();
            services.AddScoped<ICartItemRepository, CartItemRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderItemRepository, OrderItemRepository>();
            services.AddScoped<IReviewRepository, ReviewRepository>();
            services.AddScoped<IMessageRepository, MessageRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IProductImageRepository, ProductImageRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // =====================================================
            // APPLICATION SERVICES
            // =====================================================
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IEmailService, EmailService>();

            // =====================================================
            // BACKGROUND JOBS
            // =====================================================
            services.AddHostedService<AuthTokenCleanupJob>();
            services.AddHostedService<PaymentCleanupService>();

            return services;
        }
    }
}
