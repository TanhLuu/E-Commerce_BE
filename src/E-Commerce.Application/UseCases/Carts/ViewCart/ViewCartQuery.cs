using MediatR;
using E_Commerce.Application.Models.Carts.ViewCart;

namespace E_Commerce.Application.UseCases.Carts.ViewCart;

public record ViewCartQuery(Guid CustomerId)
    : IRequest<ViewCartResponse>;
