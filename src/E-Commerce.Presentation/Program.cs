using E_Commerce.Application;
using E_Commerce.Infrastructure.Identity;
using E_Commerce.Infrastructure.Seed;
using E_Commerce.Presentation.Extensions;
using E_Commerce.Presentation.Hubs;
using E_Commerce.Presentation.Middlewares;
using E_Commerce.Presentation.SignalR;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Threading.RateLimiting;


var builder = WebApplication.CreateBuilder(args);

// =====================================================
// CONFIGURATION – LOAD SECRETS SAFELY
// =====================================================
// Local file for development (ignored by git). Elsewhere use environment variables.
if (builder.Environment.IsDevelopment())
{
    builder.Configuration
        .AddJsonFile("appsettings.Secrets.json", optional: true, reloadOnChange: true);
}

// =====================================================
// NETWORKING – OPTIONAL IPV4 PREFERENCE
// =====================================================
var disableIpv6 = builder.Configuration.GetValue<bool?>("Networking:DisableIPv6") ?? true;
if (disableIpv6)
{
    AppContext.SetSwitch("System.Net.DisableIPv6", true);
}

// =====================================================
// REGISTER SERVICES
// =====================================================
builder.Services.AddAppServices(builder.Configuration);
builder.Services.AddSignalR();
builder.Services.AddSingleton<IUserIdProvider, NameIdentifierUserIdProvider>();

// =====================================================
// MEDIATR + FLUENT VALIDATION
// =====================================================
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(ApplicationAssemblyMarker).Assembly));

builder.Services.AddValidatorsFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);

builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(E_Commerce.Application.Behaviors.ValidationBehavior<,>)
);

// =====================================================
// CORS (ONLY ONE – SIGNALR COMPATIBLE)
// =====================================================
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// =====================================================
// CONTROLLERS
// =====================================================
builder.Services.AddControllers(options =>
{
    // FluentValidation reports missing fields with its own messages.
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

// =====================================================
// RATE LIMITING – PASSWORD GUESSING AND EMAIL FLOODING
// =====================================================
var authRequestsPerMinute = builder.Configuration.GetValue("RateLimiting:AuthPerMinute", 10);

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = authRequestsPerMinute,
            Window = TimeSpan.FromMinutes(1)
        }));
});

// =====================================================
// SWAGGER
// =====================================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "E-Commerce API",
        Version = "v1",
        Description = "E-Commerce Backend API"
    });

    var jwtSecurityScheme = new OpenApiSecurityScheme
    {
        Scheme = "bearer",
        BearerFormat = "JWT",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Description = "Enter 'Bearer {token}'",
        Reference = new OpenApiReference
        {
            Id = "Bearer",
            Type = ReferenceType.SecurityScheme
        }
    };

    c.AddSecurityDefinition("Bearer", jwtSecurityScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { jwtSecurityScheme, Array.Empty<string>() }
    });
});

var app = builder.Build();

// =====================================================
// AUTO MIGRATION + SEED
// =====================================================
{
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider
        .GetRequiredService<ILoggerFactory>()
        .CreateLogger("DbSeeder");

    await db.Database.MigrateAsync();
    await DbSeeder.SeedAdminAsync(
        db,
        app.Configuration["SeedAdmin:Email"],
        app.Configuration["SeedAdmin:Password"],
        logger);
}
// =====================================================
// PIPELINE (ORDER IS CRITICAL)
// =====================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "E-Commerce API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseRouting();

app.UseCors("AllowFrontend");

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<ChatHub>("/hubs/chat");

app.Run();

public partial class Program { }
