using MediatR;
using E_Commerce.Application.Models.Orders.Admin;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Orders.Admin.ViewOrderDetail;

public class AdminViewOrderDetailHandler
    : IRequestHandler<AdminViewOrderDetailQuery, AdminOrderDetailResponse>
{
    private readonly IOrderRepository _orderRepository;

    public AdminViewOrderDetailHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<AdminOrderDetailResponse> Handle(
        AdminViewOrderDetailQuery request,
        CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdForAdminAsync(request.OrderId)
            ?? throw new NotFoundException("Order not found");

        return new AdminOrderDetailResponse
        {
            OrderId = order.Id,

            CustomerId = order.CustomerId,
            CustomerName = order.Customer.FullName,
            CustomerEmail = order.Customer.Email,

            Status = order.Status,
            TotalAmount = order.TotalAmount,
            Address = order.Address,
            PhoneNumber = order.PhoneNumber,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,

            Items = order.Items.Select(i => new AdminOrderItemResponse
            {
                ProductId = i.ProductId,
                ProductName = i.Product.Name,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList(),

            Payments = order.Payments.Select(p => new AdminPaymentResponse
            {
                PaymentId = p.Id,
                Method = p.Method,
                Status = p.Status,
                Amount = p.Amount,
                Currency = p.Currency,
                OrderCode = p.OrderCode,
                PaymentLinkId = p.PaymentLinkId,
                CheckoutUrl = p.CheckoutUrl,
                QrCode = p.QrCode,
                CreatedAt = p.CreatedAt,
                PaidAt = p.PaidAt
            }).ToList()
        };
    }
}
