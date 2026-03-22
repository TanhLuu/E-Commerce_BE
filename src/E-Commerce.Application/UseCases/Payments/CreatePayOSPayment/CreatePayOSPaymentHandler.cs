using MediatR;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Application.Models.Payments;
using E_Commerce.Application.Common.Errors;
using System.Net;

namespace E_Commerce.Application.UseCases.Payments.CreatePayOSPayment;

public class CreatePayOSPaymentHandler
    : IRequestHandler<CreatePayOSPaymentCommand, CreatePaymentResponse>
{
    private readonly IOrderRepository _orderRepo;
    private readonly IPaymentRepository _paymentRepo;
    private readonly IPaymentGateway _gateway;

    public CreatePayOSPaymentHandler(
        IOrderRepository orderRepo,
        IPaymentRepository paymentRepo,
        IPaymentGateway gateway)
    {
        _orderRepo = orderRepo;
        _paymentRepo = paymentRepo;
        _gateway = gateway;
    }

    public async Task<CreatePaymentResponse> Handle(
        CreatePayOSPaymentCommand request,
        CancellationToken ct)
    {
        var order = await _orderRepo.GetByIdAsync(request.OrderId)
            ?? throw new AppException(
                AppErrorCode.OrderNotFound,
                "Order not found",
                HttpStatusCode.NotFound);

        if (order.Status != OrderStatus.Pending)
            throw new AppException(
                AppErrorCode.OrderInvalidStatus,
                "Order invalid status",
                HttpStatusCode.Conflict);

        var orderCode = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        var (checkoutUrl, qrCode) =
            await _gateway.CreatePaymentAsync(
                orderCode,
                order.TotalAmount,
                order.Id.ToString()[..8]);

        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            Amount = order.TotalAmount,
            Method = PaymentMethod.PayOS,
            Status = PaymentStatus.Pending,
            OrderCode = orderCode,
            CheckoutUrl = checkoutUrl,
            QrCode = qrCode,
            CreatedAt = DateTime.UtcNow,
            ExpiredAt = DateTime.UtcNow.AddMinutes(15)
        };

        await _paymentRepo.AddAsync(payment, ct);
        await _paymentRepo.SaveChangesAsync(ct);

        return new CreatePaymentResponse
        {
            CheckoutUrl = checkoutUrl,
            QrCode = qrCode
        };
    }
}
