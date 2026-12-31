using MediatR;
using E_Commerce.Application.Models.Payments;

namespace E_Commerce.Application.UseCases.Payments.Admin.ViewAllPayments;

public record ViewAllPaymentsQuery()
    : IRequest<IEnumerable<PaymentListResponse>>;
