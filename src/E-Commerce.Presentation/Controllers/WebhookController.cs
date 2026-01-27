using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using PayOS;
using PayOS.Models.Webhooks;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Presentation.Controllers;

[ApiController]
[Route("api/webhooks/payos")]
public class WebhookController : ControllerBase
{
    private readonly PayOSClient _payOSClient;
    private readonly IPaymentRepository _paymentRepository;

    public WebhookController(
        PayOSClient payOSClient,
        IPaymentRepository paymentRepository)
    {
        _payOSClient = payOSClient;
        _paymentRepository = paymentRepository;
    }

    [HttpPost]
    [Consumes("application/json")]
    public async Task<IActionResult> Handle([FromBody] Webhook webhook)
    {
        if (webhook == null)
            return BadRequest();

        WebhookData verifiedData;

        try
        {
            // ✅ ĐÚNG SDK PAYOS
            verifiedData = await _payOSClient.Webhooks.VerifyAsync(webhook);
        }
        catch
        {
            // chữ ký sai → vẫn trả 200 để PayOS không retry
            return Ok();
        }

        // ❌ KHÔNG dùng verifiedData để map
        // 👉 vì WebhookData không chứa đủ thông tin transaction

        // 👉 Parse raw payload
        var rawJson = JsonSerializer.Serialize(webhook.Data);
        using var doc = JsonDocument.Parse(rawJson);

        var data = doc.RootElement;

        var orderCode = data.GetProperty("orderCode").GetInt64();
        var reference = data.GetProperty("reference").GetString();

        // 🔍 Lookup payment bằng OrderCode
        var payment =
            await _paymentRepository.GetByOrderCodeAsync(orderCode);

        if (payment == null)
            return Ok(); // tránh retry

        if (payment.Status == PaymentStatus.Paid)
            return Ok();

        payment.Status = PaymentStatus.Paid;
        payment.ProviderTransactionId = reference;
        payment.PaidAt = DateTime.UtcNow;

        await _paymentRepository.UpdateAsync(payment);
        await _paymentRepository.SaveChangesAsync();

        return Ok(new { message = "Payment processed successfully" });
    }
}
