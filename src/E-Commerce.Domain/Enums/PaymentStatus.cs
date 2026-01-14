namespace E_Commerce.Domain.Enums;

/// <summary>
/// Trạng thái thanh toán
/// </summary>
public enum PaymentStatus
{
    PENDING = 0,
    PAID = 1,
    FAILED = 2,
    REFUNDED = 3
}
