using E_Commerce.Domain.Enums;

namespace E_Commerce.Application.Models.Orders.Checkout;

public class CheckoutRequest
{
    public string Address { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public PaymentMethod PaymentMethod { get; set; } // 🔥 PAYOS / COD
}
