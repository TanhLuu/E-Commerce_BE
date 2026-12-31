using E_Commerce.Application.Common.Errors;
using E_Commerce.Application.Services;
using E_Commerce.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Infrastructure.Jobs;

/// <summary>Cancels orders whose online payment expired and returns their items to stock.</summary>
public class PaymentCleanupService : BackgroundService
{
    private static readonly TimeSpan RunInterval = TimeSpan.FromMinutes(1);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PaymentCleanupService> _logger;

    public PaymentCleanupService(
        IServiceScopeFactory scopeFactory,
        ILogger<PaymentCleanupService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(RunInterval);

        do
        {
            try
            {
                await RunOnceAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Payment cleanup failed; it runs again in {Interval}", RunInterval);
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    public async Task RunOnceAsync(CancellationToken ct)
    {
        List<Guid> orderIds;

        using (var scope = _scopeFactory.CreateScope())
        {
            var expired = await scope.ServiceProvider
                .GetRequiredService<IPaymentRepository>()
                .GetExpiredPendingAsync(DateTime.UtcNow, ct);

            orderIds = expired.Select(x => x.OrderId).Distinct().ToList();
        }

        foreach (var orderId in orderIds)
        {
            // One scope per order: a failure must not leave tracked changes behind for the next one.
            using var scope = _scopeFactory.CreateScope();

            try
            {
                await scope.ServiceProvider
                    .GetRequiredService<OrderPaymentService>()
                    .CancelOrderAsync(orderId, "Payment expired", ct);
            }
            catch (AppException ex)
            {
                // Paid at the last moment, or PayOS is unreachable and the next run tries again.
                _logger.LogWarning(ex, "Order {OrderId} with an expired payment was not cancelled", orderId);
            }
        }
    }
}
