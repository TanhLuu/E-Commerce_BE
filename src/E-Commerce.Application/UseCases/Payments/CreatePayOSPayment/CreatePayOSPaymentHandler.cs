using System.Net;
using System.Security.Cryptography;
using E_Commerce.Application.Models.Payments;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;
using MediatR;

namespace E_Commerce.Application.UseCases.Payments.CreatePayOSPayment;

public class CreatePayOSPaymentHandler
    : IRequestHandler<CreatePayOSPaymentCommand, CreatePaymentResponse>
{
    private static readonly TimeSpan PaymentWindow = TimeSpan.FromMinutes(15);

    private readonly IOrderRepository _orderRepo;
    private readonly IPaymentRepository _paymentRepo;
    private readonly IPaymentGateway _gateway;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePayOSPaymentHandler(
        IOrderRepository orderRepo,
        IPaymentRepository paymentRepo,
        IPaymentGateway gateway,
        IUnitOfWork unitOfWork)
    {
        _orderRepo = orderRepo;
        _paymentRepo = paymentRepo;
        _gateway = gateway;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreatePaymentResponse> Handle(
        CreatePayOSPaymentCommand request,
        CancellationToken ct)
    {
        await _unitOfWork.BeginTransactionAsync(ct);

        try
        {
            // The lock keeps a double click from creating two payment links for one order.
            var order = await _orderRepo.GetByIdForUpdateAsync(request.OrderId, ct);

            if (order is null || order.CustomerId != request.CustomerId)
                throw new AppException(
                    AppErrorCode.OrderNotFound,
                    "Order not found",
                    HttpStatusCode.NotFound);

            if (order.Status != OrderStatus.Pending)
                throw new AppException(
                    AppErrorCode.OrderInvalidStatus,
                    "Order invalid status",
                    HttpStatusCode.Conflict);

            var pending = (await _paymentRepo.GetPendingByOrderIdAsync(order.Id, ct))
                .FirstOrDefault(x => x.Method == PaymentMethod.PayOS);

            if (pending is null)
            {
                pending = await CreateAsync(order, ct);
            }
            else if (pending.ExpiredAt <= DateTime.UtcNow)
            {
                throw new AppException(
                    AppErrorCode.OrderInvalidStatus,
                    "The payment window has expired and the order is being cancelled",
                    HttpStatusCode.Conflict);
            }

            await _unitOfWork.CommitAsync(ct);

            return new CreatePaymentResponse
            {
                CheckoutUrl = pending.CheckoutUrl!,
                QrCode = pending.QrCode!
            };
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }

    private async Task<Payment> CreateAsync(Order order, CancellationToken ct)
    {
        var now = DateTime.UtcNow;

        // Millisecond timestamp plus three random digits; stays below PayOS's 2^53 - 1 limit.
        var orderCode =
            new DateTimeOffset(now).ToUnixTimeMilliseconds() * 1000
            + RandomNumberGenerator.GetInt32(1000);

        var expiresAt = now.Add(PaymentWindow);

        var (checkoutUrl, qrCode) = await _gateway.CreatePaymentAsync(
            orderCode,
            order.TotalAmount,
            order.Id.ToString()[..8],
            expiresAt);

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
            CreatedAt = now,
            ExpiredAt = expiresAt
        };

        await _paymentRepo.AddAsync(payment, ct);
        return payment;
    }
}
