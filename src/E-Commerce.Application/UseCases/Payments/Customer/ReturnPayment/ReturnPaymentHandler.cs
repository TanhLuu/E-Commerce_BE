using MediatR;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Payments.Customer.ReturnPayment;

public class ReturnPaymentHandler
    : IRequestHandler<ReturnPaymentCommand, Unit>
{
    private readonly IPaymentRepository _paymentRepo;
    private readonly IOrderRepository _orderRepo;
    private readonly IPaymentGateway _gateway;

    public ReturnPaymentHandler(
        IPaymentRepository paymentRepo,
        IOrderRepository orderRepo,
        IPaymentGateway gateway)
    {
        _paymentRepo = paymentRepo;
        _orderRepo = orderRepo;
        _gateway = gateway;
    }

    public async Task<Unit> Handle(
        ReturnPaymentCommand request,
        CancellationToken ct)
    {
        var order = await _orderRepo.GetByIdAsync(request.OrderId)
            ?? throw new Exception("Order not found");

        if (order.CustomerId != request.CustomerId)
            throw new UnauthorizedAccessException();

        var payment = await _paymentRepo.GetByOrderIdAsync(order.Id, ct)
            ?? throw new Exception("Payment not found");

        if (payment.Status != PaymentStatus.Pending)
            return Unit.Value;

        if (payment.ExpiredAt < DateTime.UtcNow)
            throw new Exception("Payment expired");

        var paid = await _gateway.VerifyPaymentAsync(payment.OrderCode);

        if (!paid)
            throw new Exception("Payment not completed");

        payment.Status = PaymentStatus.Paid;
        payment.PaidAt = DateTime.UtcNow;
        order.Status = OrderStatus.Processing;

        await _paymentRepo.UpdateAsync(payment);
        _orderRepo.Update(order);

        await _paymentRepo.SaveChangesAsync(ct);
        await _orderRepo.SaveChangesAsync();

        return Unit.Value;
    }
}
