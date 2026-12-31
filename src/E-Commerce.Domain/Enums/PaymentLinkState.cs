namespace E_Commerce.Domain.Enums;

/// <summary>State of a payment link as reported by the payment gateway.</summary>
public enum PaymentLinkState
{
    Pending = 0,
    Paid = 1,
    Closed = 2
}
