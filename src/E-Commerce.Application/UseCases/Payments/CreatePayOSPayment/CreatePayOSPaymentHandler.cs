using MediatR;
using System.Net;
using Microsoft.Extensions.Logging;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Domain.ValueObjects;
using E_Commerce.Application.Models.Payments;
using E_Commerce.Application.Common.Errors;

namespace E_Commerce.Application.UseCases.Payments.CreatePayOSPayment;

public class CreatePayOSPaymentHandler
    : IRequestHandler<CreatePayOSPaymentCommand, CreatePaymentResponse>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IPaymentGateway _paymentGateway;
    private readonly ILogger<CreatePayOSPaymentHandler> _logger;

    public CreatePayOSPaymentHandler(
        IOrderRepository orderRepository,
        IPaymentRepository paymentRepository,
        IPaymentGateway paymentGateway,
        ILogger<CreatePayOSPaymentHandler> logger)
    {
        _orderRepository = orderRepository;
        _paymentRepository = paymentRepository;
        _paymentGateway = paymentGateway;
        _logger = logger;
    }

    public async Task<CreatePaymentResponse> Handle(
    CreatePayOSPaymentCommand request,
    CancellationToken ct)
    {
        // =====================================================
        // 1. LOAD ORDER
        // =====================================================
        var order = await _orderRepository.GetByIdAsync(request.OrderId);

        if (order == null)
            throw new AppException(
                AppErrorCode.OrderNotFound,
                $"Order '{request.OrderId}' was not found.",
                HttpStatusCode.NotFound);

        if (order.Status != OrderStatus.Pending)
            throw new AppException(
                AppErrorCode.OrderInvalidStatus,
                $"Cannot create payment when order status is '{order.Status}'.",
                HttpStatusCode.Conflict);

        if (order.TotalAmount <= 0)
            throw new AppException(
                AppErrorCode.PaymentGatewayFailed,
                "Order total amount must be greater than 0.",
                HttpStatusCode.BadRequest);

        // =====================================================
        // 2. PREVENT DUPLICATE PAYMENTS
        // =====================================================
        var existingPayment =
            await _paymentRepository.GetByOrderIdAsync(order.Id, ct);

        if (existingPayment != null &&
            existingPayment.Method == PaymentMethod.PayOS &&
            existingPayment.Status == PaymentStatus.Pending)
        {
            _logger.LogInformation(
                "PayOS payment already exists for OrderId={OrderId}",
                order.Id);

            throw new AppException(
                AppErrorCode.PaymentAlreadyExists,
                "A PayOS payment already exists for this order.",
                HttpStatusCode.Conflict);
        }

        // =====================================================
        // 3. GENERATE ORDER CODE (🔥 DUY NHẤT 1 NƠI)
        // =====================================================
        var orderCode = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        // =====================================================
        // 4. CREATE PAYMENT VIA PAYOS
        // =====================================================
        PaymentGatewayResult gatewayResult;

        try
        {
            gatewayResult =
                await _paymentGateway.CreatePaymentAsync(
                    order,
                    orderCode,
                    ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "PayOS payment creation failed for OrderId={OrderId}",
                order.Id);

            throw new AppException(
                AppErrorCode.PaymentGatewayFailed,
                "Failed to create payment via PayOS.",
                HttpStatusCode.BadGateway,
                ex);
        }

        // =====================================================
        // 5. SAVE PAYMENT (🔥 LƯU ORDER CODE)
        // =====================================================
        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            Amount = order.TotalAmount,
            Currency = "VND",

            Method = PaymentMethod.PayOS,
            Status = PaymentStatus.Pending,

            OrderCode = orderCode, // 🔥 BẮT BUỘC
            PaymentLinkId = gatewayResult.ExternalPaymentId,
            CheckoutUrl = gatewayResult.CheckoutUrl,
            QrCode = gatewayResult.QrCode,

            CreatedAt = DateTime.UtcNow
        };

        await _paymentRepository.AddAsync(payment, ct);
        await _paymentRepository.SaveChangesAsync(ct);

        _logger.LogInformation(
            "PayOS payment created successfully. OrderId={OrderId}, OrderCode={OrderCode}, PaymentLinkId={PaymentLinkId}",
            order.Id,
            orderCode,
            gatewayResult.ExternalPaymentId);

        // =====================================================
        // 6. RESPONSE
        // =====================================================
        return new CreatePaymentResponse
        {
            CheckoutUrl = gatewayResult.CheckoutUrl,
            QrCode = gatewayResult.QrCode
        };
    }

}
