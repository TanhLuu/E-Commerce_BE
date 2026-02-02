// Infrastructure/Jobs/PaymentCleanupService.cs
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace E_Commerce.Infrastructure.Jobs;

public class PaymentCleanupService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public PaymentCleanupService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();

            var paymentRepo =
                scope.ServiceProvider.GetRequiredService<IPaymentRepository>();
            var orderRepo =
                scope.ServiceProvider.GetRequiredService<IOrderRepository>();

            var expired =
                await paymentRepo.GetExpiredPendingAsync(
                    DateTime.UtcNow, stoppingToken);

            foreach (var payment in expired)
            {
                payment.Status = PaymentStatus.Cancelled;
                payment.Order.Status = OrderStatus.Cancelled;
            }

            await paymentRepo.SaveChangesAsync(stoppingToken);
            await orderRepo.SaveChangesAsync();

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}
