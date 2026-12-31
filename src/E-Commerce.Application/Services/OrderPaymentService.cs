using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Application.Services;

/// <summary>
/// The only place that cancels orders and settles payments. Every path (customer, staff,
/// PayOS webhook, expiry job) goes through here, so stock is restored exactly once.
/// </summary>
public class OrderPaymentService
{
    private readonly IOrderRepository _orders;
    private readonly IPaymentRepository _payments;
    private readonly IProductRepository _products;
    private readonly IPaymentGateway _gateway;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<OrderPaymentService> _logger;

    public OrderPaymentService(
        IOrderRepository orders,
        IPaymentRepository payments,
        IProductRepository products,
        IPaymentGateway gateway,
        IUnitOfWork unitOfWork,
        ILogger<OrderPaymentService> logger)
    {
        _orders = orders;
        _payments = payments;
        _products = products;
        _gateway = gateway;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <summary>
    /// Cancels a pending order, closes its payment links and returns its items to stock.
    /// </summary>
    public async Task CancelOrderAsync(Guid orderId, string reason, CancellationToken ct = default)
    {
        await _unitOfWork.BeginTransactionAsync(ct);

        try
        {
            var order = await _orders.GetByIdForUpdateAsync(orderId, ct)
                ?? throw new NotFoundException("Order not found");

            if (order.Status != OrderStatus.Pending)
                throw new ConflictException(
                    $"Order cannot be cancelled when status is '{order.Status}'");

            var pending = await _payments.GetPendingByOrderIdAsync(orderId, ct);

            foreach (var payment in pending)
            {
                if (payment.Method == PaymentMethod.PayOS)
                {
                    // The customer may have paid just before cancelling.
                    var state = await _gateway.GetStateAsync(payment.OrderCode);

                    if (state == PaymentLinkState.Paid)
                    {
                        Settle(payment, order);
                        await _unitOfWork.CommitAsync(ct);
                        throw new ConflictException("Order has already been paid");
                    }

                    if (state == PaymentLinkState.Pending)
                        await _gateway.CancelAsync(payment.OrderCode, reason);
                }

                payment.Status = PaymentStatus.Cancelled;
            }

            foreach (var item in order.Items)
                await _products.IncreaseStockAsync(item.ProductId, item.Quantity, ct);

            order.Status = OrderStatus.Cancelled;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.CommitAsync(ct);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }

    /// <summary>
    /// Marks a payment as paid. Safe to call repeatedly: PayOS can deliver a webhook more than once.
    /// </summary>
    /// <returns>False when the order code is unknown.</returns>
    public async Task<bool> ConfirmPaidAsync(long orderCode, CancellationToken ct = default)
    {
        var known = await _payments.GetByOrderCodeAsync(orderCode, ct);
        if (known is null)
            return false;

        await _unitOfWork.BeginTransactionAsync(ct);

        try
        {
            var order = await _orders.GetByIdForUpdateAsync(known.OrderId, ct)
                ?? throw new NotFoundException("Order not found");

            // Read again: the lock may have waited for another request to change it.
            await _payments.ReloadAsync(known, ct);

            if (known.Status != PaymentStatus.Paid)
                Settle(known, order);

            await _unitOfWork.CommitAsync(ct);
            return true;
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }

    private void Settle(Payment payment, Order order)
    {
        payment.Status = PaymentStatus.Paid;
        payment.PaidAt = DateTime.UtcNow;

        if (order.Status == OrderStatus.Pending)
        {
            order.Status = OrderStatus.Processing;
            order.UpdatedAt = DateTime.UtcNow;
            return;
        }

        _logger.LogError(
            "Payment {PaymentId} was paid while order {OrderId} is {OrderStatus}; a manual refund is required",
            payment.Id, order.Id, order.Status);
    }
}
