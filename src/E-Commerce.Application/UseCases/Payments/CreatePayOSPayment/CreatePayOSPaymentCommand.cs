using MediatR;
using E_Commerce.Application.Models.Payments;

namespace E_Commerce.Application.UseCases.Payments.CreatePayOSPayment;

public record CreatePayOSPaymentCommand(Guid OrderId, Guid CustomerId)
    : IRequest<CreatePaymentResponse>;
