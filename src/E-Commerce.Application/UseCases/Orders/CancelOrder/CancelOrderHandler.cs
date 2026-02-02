using MediatR;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;

using DomainOrder = E_Commerce.Domain.Entities.Order;
using DomainProduct = E_Commerce.Domain.Entities.Product;

namespace E_Commerce.Application.UseCases.Orders.CancelOrder;

public class CancelOrderHandler
    : IRequestHandler<CancelOrderCommand>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CancelOrderHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        CancelOrderCommand request,
        CancellationToken ct)
    {
        await _unitOfWork.BeginTransactionAsync(ct);

        try
        {
            // 🔍 LOAD ORDER + ITEMS
            DomainOrder order = await _orderRepository.GetByIdAsync(request.OrderId)
                ?? throw new Exception("Order not found");

            // ❌ CHỈ HUỶ KHI PENDING
            if (order.Status != OrderStatus.Pending)
            {
                throw new Exception(
                    $"Order cannot be cancelled when status is '{order.Status}'");
            }

            // ================= HOÀN STOCK =================
            foreach (var item in order.Items)
            {
                DomainProduct product = await _productRepository
                    .GetByIdAsync(item.ProductId)
                    ?? throw new Exception("Product not found");

                product.Stock += item.Quantity;
                _productRepository.Update(product);
            }

            // ================= UPDATE ORDER =================
            order.Status = OrderStatus.Cancelled;
            order.UpdatedAt = DateTime.UtcNow;

            _orderRepository.Update(order);

            // ================= SAVE =================
            await _productRepository.SaveChangesAsync();
            await _orderRepository.SaveChangesAsync();

            await _unitOfWork.CommitAsync(ct);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }
}
