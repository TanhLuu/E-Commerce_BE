namespace E_Commerce.Application.Models.Payments;

public class CreatePaymentResponse
{
    public string CheckoutUrl { get; set; } = null!;
    public string QrCode { get; set; } = null!;
}
