using E_Commerce.Application.Common.Options;
using E_Commerce.Application;
using E_Commerce.Application.Interfaces;
using E_Commerce.Application.Services;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using E_Commerce.Infrastructure.Jobs;
using E_Commerce.Infrastructure.Repositories;
using E_Commerce.Infrastructure.Security;
using E_Commerce.Infrastructure.Services;
using E_Commerce.Infrastructure.Services.Payments;
using E_Commerce.Presentation.SignalR;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PayOS;
using System;
using System.Security.Claims;
using System.Text;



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
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(
                    config.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly("E-Commerce.Infrastructure")
                ));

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

            // HMAC-SHA256 needs a key of at least 256 bits.
            if (Encoding.UTF8.GetByteCount(jwtSettings.SecretKey ?? string.Empty) < 32)
                throw new InvalidOperationException(
                    "Jwt:SecretKey must be configured with at least 32 characters.");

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
                Encoding.UTF8.GetBytes(jwtSettings.SecretKey!)
            ),

            ClockSkew = TimeSpan.FromSeconds(30),

            NameClaimType = ClaimTypes.NameIdentifier,
            RoleClaimType = "role"
        };

        // 🔥🔥🔥 FIX QUAN TRỌNG NHẤT CHO SIGNALR
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];

                var path = context.HttpContext.Request.Path;

                if (!string.IsNullOrEmpty(accessToken) &&
                    path.StartsWithSegments("/hubs/chat"))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            }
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
            services.AddScoped<IConversationRepository, ConversationRepository>();
            services.AddScoped<IChatRealtimeNotifier, ChatRealtimeNotifier>();
            services.AddScoped<ChatService>();
            services.AddScoped<OrderPaymentService>();



            // =====================================================
            // APPLICATION SERVICES
            // =====================================================
services.AddSingleton(
                config.GetSection(FrontendOptions.SectionName).Get<FrontendOptions>()
                    ?? new FrontendOptions());
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IEmailService, EmailService>();

            // =====================================================
            // BACKGROUND JOBS
            // =====================================================
            services.AddHostedService<AuthTokenCleanupJob>();
            services.AddHostedService<PaymentCleanupService>();
            services.AddSingleton<OnlineUserTracker>();

            services.AddScoped<IOnlineStaffProvider, OnlineStaffProvider>();
            services.AddScoped<IConversationRealtimeNotifier, ConversationRealtimeNotifier>();


            return services;
        }
    }
}
