namespace E_Commerce.Application.Common.Errors;

public static class AppErrorCode
{
    // Order
    public const string OrderNotFound = "ORDER_NOT_FOUND";
    public const string OrderInvalidStatus = "ORDER_INVALID_STATUS";

    // Payment
    public const string PaymentAlreadyExists = "PAYMENT_ALREADY_EXISTS";
    public const string PaymentNotFound = "PAYMENT_NOT_FOUND";

    // PayOS
    public const string PaymentGatewayFailed = "PAYMENT_GATEWAY_FAILED";
    public const string InvalidWebhookSignature = "INVALID_WEBHOOK_SIGNATURE";
}
