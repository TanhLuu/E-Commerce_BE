using MediatR;
using E_Commerce.Application.Models.Payments;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Payments.ViewPaymentDetail;

public class ViewPaymentDetailHandler
    : IRequestHandler<ViewPaymentDetailQuery, PaymentDetailResponse>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IOrderRepository _orderRepository;

    public ViewPaymentDetailHandler(
        IPaymentRepository paymentRepository,
        IOrderRepository orderRepository)
    {
        _paymentRepository = paymentRepository;
        _orderRepository = orderRepository;
    }

    public async Task<PaymentDetailResponse> Handle(
        ViewPaymentDetailQuery request,
        CancellationToken ct)
    {
        // ✅ LẤY THEO PAYMENT ID (GUID)
        var payment = await _paymentRepository
            .GetByIdAsync(request.PaymentId, ct)
            ?? throw new NotFoundException("Payment not found");

        var order = await _orderRepository.GetByIdAsync(payment.OrderId)
            ?? throw new NotFoundException("Order not found");

        // 🔒 chỉ owner mới xem được
        if (order.CustomerId != request.CustomerId)
            throw new ForbiddenException();

        return new PaymentDetailResponse
        {
            PaymentId = payment.Id,
            OrderId = payment.OrderId,

            Amount = payment.Amount,
            Currency = payment.Currency,

            Method = payment.Method,
            Status = payment.Status,

            OrderCode = payment.OrderCode,
            CheckoutUrl = payment.CheckoutUrl,
            QrCode = payment.QrCode,
            PaymentLinkId = payment.PaymentLinkId,

            CreatedAt = payment.CreatedAt,
            PaidAt = payment.PaidAt
        };
    }
}
