using MediatR;
using E_Commerce.Application.Models.Payments;

namespace E_Commerce.Application.UseCases.Payments.Customer.CancelPayment;

public record CancelPaymentCommand(
    Guid OrderId,
    Guid CustomerId
) : IRequest<PaymentActionResponse>;
