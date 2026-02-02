using MediatR;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Application.Models.Payments;

using DomainPayment = E_Commerce.Domain.Entities.Payment;
using DomainOrder = E_Commerce.Domain.Entities.Order;
using DomainProduct = E_Commerce.Domain.Entities.Product;

namespace E_Commerce.Application.UseCases.Payments.Customer.CancelPayment;

public class CancelPaymentHandler
    : IRequestHandler<CancelPaymentCommand, PaymentActionResponse>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CancelPaymentHandler(
        IPaymentRepository paymentRepository,
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _paymentRepository = paymentRepository;
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PaymentActionResponse> Handle(
        CancelPaymentCommand request,
        CancellationToken ct)
    {
        await _unitOfWork.BeginTransactionAsync(ct);

        try
        {
            // 🔥 LOAD ORDER + ITEMS + PRODUCT (BẮT BUỘC)
            DomainOrder order = await _orderRepository.GetByIdAsync(request.OrderId)
                ?? throw new Exception("Order not found");

            if (order.CustomerId != request.CustomerId)
                throw new UnauthorizedAccessException();

            DomainPayment payment = await _paymentRepository
                .GetByOrderIdAsync(order.Id, ct)
                ?? throw new Exception("Payment not found");

            // ❌ ĐÃ THANH TOÁN → KHÔNG HUỶ
            if (payment.Status == PaymentStatus.Paid)
            {
                return BuildResponse(payment, order);
            }

            if (payment.Status == PaymentStatus.Pending)
            {
                // ================= RESTORE STOCK =================
                if (!order.Items.Any())
                    throw new Exception("Order items not loaded – cannot restore stock");

                foreach (var item in order.Items)
                {
                    DomainProduct product = await _productRepository
                        .GetByIdAsync(item.ProductId)
                        ?? throw new Exception("Product not found");

                    product.Stock += item.Quantity;
                    _productRepository.Update(product);
                }

                // ================= UPDATE STATUS =================
                payment.Status = PaymentStatus.Cancelled;
                order.Status = OrderStatus.Cancelled;
                order.UpdatedAt = DateTime.UtcNow;

                await _productRepository.SaveChangesAsync();
                await _paymentRepository.UpdateAsync(payment);
                _orderRepository.Update(order);

                await _paymentRepository.SaveChangesAsync(ct);
                await _orderRepository.SaveChangesAsync();

                await _unitOfWork.CommitAsync(ct);
            }

            return BuildResponse(payment, order);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }

    private static PaymentActionResponse BuildResponse(
        DomainPayment payment,
        DomainOrder order)
    {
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
