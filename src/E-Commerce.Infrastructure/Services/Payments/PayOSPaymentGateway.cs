using PayOS;
using PayOS.Exceptions;
using PayOS.Models;
using PayOS.Models.V2.PaymentRequests;
using E_Commerce.Application.Common.Errors;
using E_Commerce.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System.Net;

namespace E_Commerce.Infrastructure.Services.Payments;

public class PayOSPaymentGateway : IPaymentGateway
{
    private readonly PayOSClient _client;
    private readonly ILogger<PayOSPaymentGateway> _logger;

    public PayOSPaymentGateway(
        PayOSClient client,
        ILogger<PayOSPaymentGateway> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<(string checkoutUrl, string qrCode)> CreatePaymentAsync(
    long orderCode,
    decimal amount,
    string description)
    {
        var request = new CreatePaymentLinkRequest
        {
            OrderCode = orderCode,
            Amount = (long)amount,
            Description = description,
            ReturnUrl = $"http://localhost:5173/payment/success?orderCode={orderCode}",
            CancelUrl = $"http://localhost:5173/payment/cancel?orderCode={orderCode}"
        };

        var res = await ExecuteWithRetryAsync(
            () => _client.PaymentRequests.CreateAsync(request),
            $"create payment link for orderCode={orderCode}");

        return (res.CheckoutUrl, res.QrCode);
    }


    public async Task<bool> VerifyPaymentAsync(long orderCode)
    {
        var info = await ExecuteWithRetryAsync(
            () => _client.PaymentRequests.GetAsync(orderCode),
            $"verify payment status for orderCode={orderCode}");

        return info.Status == PaymentLinkStatus.Paid;
    }

    private async Task<T> ExecuteWithRetryAsync<T>(
        Func<Task<T>> action,
        string operationName)
    {
        const int maxAttempts = 3;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                return await action();
            }
            catch (ConnectionException ex) when (attempt < maxAttempts)
            {
                var delayMs = 250 * attempt;
                _logger.LogWarning(
                    ex,
                    "Transient PayOS connection error on attempt {Attempt}/{MaxAttempts} while trying to {Operation}. Retrying in {DelayMs}ms.",
                    attempt,
                    maxAttempts,
                    operationName,
                    delayMs);

                await Task.Delay(delayMs);
            }
            catch (ConnectionException ex)
            {
                throw BuildGatewayUnavailableException(operationName, ex);
            }
            catch (HttpRequestException ex)
            {
                throw BuildGatewayUnavailableException(operationName, ex);
            }
            catch (TaskCanceledException ex)
            {
                throw BuildGatewayUnavailableException(operationName, ex);
            }
        }

        throw new AppException(
            AppErrorCode.PaymentGatewayFailed,
            "PayOS is currently unavailable. Please try again.",
            HttpStatusCode.ServiceUnavailable);
    }

    private static AppException BuildGatewayUnavailableException(
        string operationName,
        Exception innerException)
    {
        return new AppException(
            AppErrorCode.PaymentGatewayFailed,
            $"Cannot reach PayOS while attempting to {operationName}. Please try again.",
            HttpStatusCode.ServiceUnavailable,
            innerException);
    }
}
