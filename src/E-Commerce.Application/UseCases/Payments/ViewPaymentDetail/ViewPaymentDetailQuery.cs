using MediatR;
using E_Commerce.Application.Models.Payments;

namespace E_Commerce.Application.UseCases.Payments.ViewPaymentDetail;

public record ViewPaymentDetailQuery(
    Guid PaymentId,
    Guid CustomerId
) : IRequest<PaymentDetailResponse>;
