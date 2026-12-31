using E_Commerce.Application.Services;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;
using MediatR;

namespace E_Commerce.Application.UseCases.Payments.Customer.ReturnPayment;

public class ReturnPaymentHandler : IRequestHandler<ReturnPaymentCommand, Unit>
{
    private readonly IPaymentRepository _paymentRepo;
    private readonly IOrderRepository _orderRepo;
    private readonly IPaymentGateway _gateway;
    private readonly OrderPaymentService _orderPayments;

    public ReturnPaymentHandler(
        IPaymentRepository paymentRepo,
        IOrderRepository orderRepo,
        IPaymentGateway gateway,
        OrderPaymentService orderPayments)
    {
        _paymentRepo = paymentRepo;
        _orderRepo = orderRepo;
        _gateway = gateway;
        _orderPayments = orderPayments;
    }

    public async Task<Unit> Handle(ReturnPaymentCommand request, CancellationToken ct)
    {
        var order = await _orderRepo.GetByIdAsync(request.OrderId);

        if (order is null || order.CustomerId != request.CustomerId)
            throw new NotFoundException("Order not found");

        var payment = await _paymentRepo.GetByOrderIdAsync(order.Id, ct)
            ?? throw new NotFoundException("Payment not found");

        // The webhook may have settled it already.
        if (payment.Status != PaymentStatus.Pending)
            return Unit.Value;

        // Never trust the redirect itself: PayOS decides whether the money arrived.
        if (await _gateway.GetStateAsync(payment.OrderCode) != PaymentLinkState.Paid)
            throw new ConflictException("Payment not completed");

        await _orderPayments.ConfirmPaidAsync(payment.OrderCode, ct);
        return Unit.Value;
    }
}
