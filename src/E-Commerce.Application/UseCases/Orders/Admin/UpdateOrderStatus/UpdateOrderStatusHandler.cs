using E_Commerce.Application.Services;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;
using MediatR;

namespace E_Commerce.Application.UseCases.Orders.Admin.UpdateOrderStatus;

public class UpdateOrderStatusHandler
    : IRequestHandler<UpdateOrderStatusCommand, Unit>
{
    // Completed is missing on purpose: only the customer confirms that the goods arrived.
    private static readonly Dictionary<OrderStatus, OrderStatus> NextStatus = new()
    {
        [OrderStatus.Pending] = OrderStatus.Processing,
        [OrderStatus.Processing] = OrderStatus.Shipped,
        [OrderStatus.Shipped] = OrderStatus.Delivered
    };

    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly OrderPaymentService _orderPayments;

    public UpdateOrderStatusHandler(
        IOrderRepository orderRepository,
        IPaymentRepository paymentRepository,
        IUnitOfWork unitOfWork,
        OrderPaymentService orderPayments)
    {
        _orderRepository = orderRepository;
        _paymentRepository = paymentRepository;
        _unitOfWork = unitOfWork;
        _orderPayments = orderPayments;
    }

    public async Task<Unit> Handle(
        UpdateOrderStatusCommand request,
        CancellationToken ct)
    {
        if (request.NewStatus == OrderStatus.Cancelled)
        {
            await _orderPayments.CancelOrderAsync(request.OrderId, "Order cancelled by staff", ct);
            return Unit.Value;
        }

        await _unitOfWork.BeginTransactionAsync(ct);

        try
        {
            var order = await _orderRepository.GetByIdForUpdateAsync(request.OrderId, ct)
                ?? throw new NotFoundException("Order not found");

            if (!NextStatus.TryGetValue(order.Status, out var allowed) ||
                allowed != request.NewStatus)
                throw new ConflictException(
                    $"Cannot change order status from '{order.Status}' to '{request.NewStatus}'");

            if (order.Status == OrderStatus.Pending &&
                (await _paymentRepository.GetPendingByOrderIdAsync(order.Id, ct)).Count > 0)
                throw new ConflictException("Order is still waiting for its online payment");

            order.Status = request.NewStatus;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.CommitAsync(ct);
            return Unit.Value;
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }
}
