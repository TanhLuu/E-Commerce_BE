using MediatR;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Orders.Checkout;

public class CheckoutHandler
    : IRequestHandler<CheckoutCommand, Guid>
{
    private readonly ICartRepository _cartRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CheckoutHandler(
        ICartRepository cartRepository,
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _cartRepository = cartRepository;
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(
        CheckoutCommand request,
        CancellationToken ct)
    {
        await _unitOfWork.BeginTransactionAsync(ct);

        try
        {
            var cart = await _cartRepository
                .GetByCustomerIdAsync(request.CustomerId, ct)
                ?? throw new Exception("Cart not found");

            // 🔥 CHỈ LẤY ITEM ĐƯỢC CHỌN
            var selectedItems = cart.Items
                .Where(x => x.IsSelected)
                .ToList();

            if (!selectedItems.Any())
                throw new Exception("No items selected for checkout");

            // 🔥 VALIDATE STOCK
            foreach (var item in selectedItems)
            {
                var product = await _productRepository
                    .GetActiveByIdAsync(item.ProductId)
                    ?? throw new Exception("Product not found");

                if (product.Stock < item.Quantity)
                    throw new Exception(
                        $"Product '{product.Name}' is out of stock");
            }

            // 🔥 CREATE ORDER
            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = request.CustomerId,
                Status = OrderStatus.AwaitingPayment,
                Address = request.Request.Address,
                PhoneNumber = request.Request.PhoneNumber,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            foreach (var item in selectedItems)
            {
                var product = await _productRepository
                    .GetByIdAsync(item.ProductId)
                    ?? throw new Exception("Product not found");

                // 🔥 TRỪ STOCK
                product.Stock -= item.Quantity;
                _productRepository.Update(product);

                order.Items.Add(new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    Price = product.Price
                });
            }

            order.TotalAmount =
                order.Items.Sum(x => x.Price * x.Quantity);

            await _orderRepository.AddAsync(order);

            // 🔥 CHỈ REMOVE ITEM ĐÃ CHECKOUT
            foreach (var item in selectedItems)
            {
                cart.Items.Remove(item);
            }

            cart.UpdatedAt = DateTime.UtcNow;

            // ❌ KHÔNG Update(cart)
            // EF CHANGE TRACKER TỰ XỬ LÝ

            await _productRepository.SaveChangesAsync();
            await _orderRepository.SaveChangesAsync();
            await _cartRepository.SaveChangesAsync(ct);

            await _unitOfWork.CommitAsync(ct);

            return order.Id;
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }
}
