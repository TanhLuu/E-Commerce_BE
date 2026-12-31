using E_Commerce.Application.Common.Options;
using E_Commerce.Domain.Enums;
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
    private readonly FrontendOptions _frontend;
    private readonly ILogger<PayOSPaymentGateway> _logger;

    public PayOSPaymentGateway(
        PayOSClient client,
        FrontendOptions frontend,
        ILogger<PayOSPaymentGateway> logger)
    {
        _client = client;
        _frontend = frontend;
        _logger = logger;
    }

    public async Task<(string checkoutUrl, string qrCode)> CreatePaymentAsync(
    long orderCode,
    decimal amount,
    string description,
    DateTime expiresAtUtc)
    {
        var request = new CreatePaymentLinkRequest
        {
            OrderCode = orderCode,
            Amount = (long)amount,
            Description = description,
            ReturnUrl = _frontend.BuildUrl($"payment/success?orderCode={orderCode}"),
            CancelUrl = _frontend.BuildUrl($"payment/cancel?orderCode={orderCode}"),
            ExpiredAt = new DateTimeOffset(expiresAtUtc).ToUnixTimeSeconds()
        };

        var res = await ExecuteWithRetryAsync(
            () => _client.PaymentRequests.CreateAsync(request),
            $"create payment link for orderCode={orderCode}");

        return (res.CheckoutUrl, res.QrCode);
    }


    public async Task<PaymentLinkState> GetStateAsync(long orderCode)
    {
        var info = await ExecuteWithRetryAsync(
            () => _client.PaymentRequests.GetAsync(orderCode),
            $"verify payment status for orderCode={orderCode}");

        return info.Status switch
        {
            PaymentLinkStatus.Paid => PaymentLinkState.Paid,
            PaymentLinkStatus.Cancelled or PaymentLinkStatus.Expired or PaymentLinkStatus.Failed
                => PaymentLinkState.Closed,
            _ => PaymentLinkState.Pending
        };
    }

    public async Task CancelAsync(long orderCode, string reason)
        => await ExecuteWithRetryAsync(
            () => _client.PaymentRequests.CancelAsync(orderCode, reason),
            $"cancel payment link for orderCode={orderCode}");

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
            catch (ApiException ex)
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
