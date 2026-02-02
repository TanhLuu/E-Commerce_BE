using MediatR;
using E_Commerce.Application.Models.Payments;

namespace E_Commerce.Application.UseCases.Payments.LookupPayment;

public record LookupPaymentQuery(
    long OrderCode,
    Guid CustomerId
) : IRequest<PaymentLookupResponse>;
