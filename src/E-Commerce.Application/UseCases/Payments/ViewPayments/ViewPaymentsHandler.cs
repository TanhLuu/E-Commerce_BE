using MediatR;
using E_Commerce.Application.Models.Payments;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Payments.ViewPayments;

public class ViewPaymentsHandler
    : IRequestHandler<ViewPaymentsQuery, IEnumerable<PaymentListResponse>>
{
    private readonly IPaymentRepository _paymentRepository;

    public ViewPaymentsHandler(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<IEnumerable<PaymentListResponse>> Handle(
        ViewPaymentsQuery request,
        CancellationToken ct)
    {
        var payments = await _paymentRepository
            .GetByCustomerIdAsync(request.CustomerId, ct);

        return payments.Select(p => new PaymentListResponse
        {
            PaymentId = p.Id,
            OrderId = p.OrderId,
            Amount = p.Amount,
            Currency = p.Currency,
            Method = p.Method,
            Status = p.Status,
            CreatedAt = p.CreatedAt
        });
    }
}
