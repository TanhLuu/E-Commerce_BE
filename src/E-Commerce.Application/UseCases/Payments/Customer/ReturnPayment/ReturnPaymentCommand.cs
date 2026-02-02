using MediatR;

namespace E_Commerce.Application.UseCases.Payments.Customer.ReturnPayment;

public record ReturnPaymentCommand(
    Guid OrderId,
    Guid CustomerId
) : IRequest<Unit>;
