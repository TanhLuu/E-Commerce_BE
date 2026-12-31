using MediatR;
using E_Commerce.Application.Models.Payments;

namespace E_Commerce.Application.UseCases.Payments.ViewPayments;

public record ViewPaymentsQuery(Guid CustomerId)
    : IRequest<IEnumerable<PaymentListResponse>>;
