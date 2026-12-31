using E_Commerce.Application.Models.Payments;
using E_Commerce.Application.Services;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;
using MediatR;

namespace E_Commerce.Application.UseCases.Payments.Customer.CancelPayment;

public class CancelPaymentHandler
    : IRequestHandler<CancelPaymentCommand, PaymentActionResponse>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly OrderPaymentService _orderPayments;

    public CancelPaymentHandler(
        IPaymentRepository paymentRepository,
        IOrderRepository orderRepository,
        OrderPaymentService orderPayments)
    {
        _paymentRepository = paymentRepository;
        _orderRepository = orderRepository;
        _orderPayments = orderPayments;
    }

    public async Task<PaymentActionResponse> Handle(
        CancelPaymentCommand request,
        CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId);

        if (order is null || order.CustomerId != request.CustomerId)
            throw new NotFoundException("Order not found");

        var payment = await _paymentRepository.GetByOrderIdAsync(order.Id, ct)
            ?? throw new NotFoundException("Payment not found");

        // PayOS sends the customer back here again on page reload, so a closed payment is not an error.
        if (payment.Status == PaymentStatus.Pending && order.Status == OrderStatus.Pending)
            await _orderPayments.CancelOrderAsync(order.Id, "Customer cancelled the payment", ct);

        return new PaymentActionResponse
        {
            PaymentId = payment.Id,
            OrderId = order.Id,
            PaymentStatus = payment.Status,
            OrderStatus = order.Status,
            UpdatedAt = DateTime.UtcNow
        };
    }
}
