using MediatR;
using E_Commerce.Application.Models.Payments;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Payments.LookupPayment;

public class LookupPaymentHandler
    : IRequestHandler<LookupPaymentQuery, PaymentLookupResponse>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IOrderRepository _orderRepository;

    public LookupPaymentHandler(
        IPaymentRepository paymentRepository,
        IOrderRepository orderRepository)
    {
        _paymentRepository = paymentRepository;
        _orderRepository = orderRepository;
    }

    public async Task<PaymentLookupResponse> Handle(
        LookupPaymentQuery request,
        CancellationToken ct)
    {
        // 1️⃣ Find payment by orderCode
        var payment = await _paymentRepository
            .GetByOrderCodeAsync(request.OrderCode, ct)
            ?? throw new NotFoundException("Payment not found");

        // 2️⃣ Load order
        var order = await _orderRepository
            .GetByIdAsync(payment.OrderId)
            ?? throw new NotFoundException("Order not found");

        // 3️⃣ Ownership check (ANTI FAKE URL)
        if (order.CustomerId != request.CustomerId)
            throw new ForbiddenException();

        // 4️⃣ Response
        return new PaymentLookupResponse
        {
            PaymentId = payment.Id,
            OrderId = order.Id,
            OrderCode = payment.OrderCode,
            PaymentStatus = payment.Status,
            OrderStatus = order.Status
        };
    }
}
