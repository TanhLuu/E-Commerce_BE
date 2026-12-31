using FluentValidation;

namespace E_Commerce.Application.UseCases.Orders.Checkout;

public class CheckoutCommandValidator
    : AbstractValidator<CheckoutCommand>
{
    public CheckoutCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("CustomerId is required");

        RuleFor(x => x.Request)
            .NotNull()
            .WithMessage("Checkout request is required");

        RuleFor(x => x.Request.PhoneNumber)
            .NotEmpty()
            .WithMessage("Phone number is required")
            .Matches(@"^\d{10}$")
            .WithMessage("Phone number must be exactly 10 digits");

        RuleFor(x => x.Request.Address)
            .NotEmpty()
            .WithMessage("Address is required")
            .MaximumLength(255);

        RuleFor(x => x.Request.PaymentMethod)
            .IsInEnum()
            .WithMessage("Invalid payment method");

    }
}
