using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Enums;
using E_Commerce.Infrastructure.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PayOS;
using PayOS.Models.Webhooks;
using Xunit;

namespace E_Commerce.IntegrationTests;

public class OrderAndPaymentTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(6)]
    public async Task Cart_rejects_quantities_that_are_not_available(int quantity)
    {
        var customer = await api.CreateUserAsync();
        var productId = await api.CreateProductAsync(stock: 5);

        var added = await customer.Client.PostAsJsonAsync("/api/cart/items", new { productId, quantity });
        Assert.False(added.IsSuccessStatusCode);

        (await customer.Client.PostAsJsonAsync("/api/cart/items", new { productId, quantity = 1 }))
            .EnsureSuccessStatusCode();
        var cartItemId = await api.QueryAsync(db =>
            db.CartItems.Where(x => x.Cart.CustomerId == customer.Id).Select(x => x.Id).SingleAsync());

        var updated = await customer.Client.PutAsJsonAsync("/api/cart/items", new { cartItemId, quantity });
        Assert.False(updated.IsSuccessStatusCode);
    }

    [Fact]
    public async Task Concurrent_checkouts_never_sell_more_than_the_stock()
    {
        const int stock = 3;
        var productId = await api.CreateProductAsync(stock);
        var customers = new List<TestUser>();

        for (var i = 0; i < 8; i++)
        {
            var customer = await api.CreateUserAsync();
            (await customer.Client.PostAsJsonAsync("/api/cart/items", new { productId, quantity = 1 }))
                .EnsureSuccessStatusCode();
            customers.Add(customer);
        }

        var responses = await Task.WhenAll(customers.Select(x => x.CheckoutAsync()));

        Assert.Equal(stock, responses.Count(x => x.IsSuccessStatusCode));
        Assert.All(responses.Where(x => !x.IsSuccessStatusCode),
            x => Assert.Equal(HttpStatusCode.Conflict, x.StatusCode));
        Assert.Equal(0, await api.GetStockAsync(productId));
    }

    [Fact]
    public async Task Cancelling_the_order_and_then_the_payment_restores_stock_once()
    {
        var customer = await api.CreateUserAsync();
        var productId = await api.CreateProductAsync(stock: 10);
        var orderId = await customer.OrderAsync(productId, 2);
        await PayWithPayOSAsync(customer, orderId);
        Assert.Equal(8, await api.GetStockAsync(productId));

        (await customer.Client.PostAsync($"/api/orders/{orderId}/cancel", null)).EnsureSuccessStatusCode();
        (await customer.Client.PostAsync($"/api/payments/{orderId}/cancel", null)).EnsureSuccessStatusCode();

        Assert.Equal(10, await api.GetStockAsync(productId));
        Assert.Equal(PaymentStatus.Cancelled, (await GetPaymentAsync(orderId)).Status);
    }

    [Fact]
    public async Task Concurrent_cancellations_restore_stock_once()
    {
        var customer = await api.CreateUserAsync();
        var productId = await api.CreateProductAsync(stock: 10);
        var orderId = await customer.OrderAsync(productId, 2);

        var responses = await Task.WhenAll(Enumerable.Range(0, 5)
            .Select(_ => customer.Client.PostAsync($"/api/orders/{orderId}/cancel", null)));

        Assert.Single(responses, x => x.IsSuccessStatusCode);
        Assert.Equal(10, await api.GetStockAsync(productId));
    }

    [Fact]
    public async Task A_paid_order_cannot_be_cancelled_even_before_the_webhook_arrives()
    {
        var customer = await api.CreateUserAsync();
        var productId = await api.CreateProductAsync(stock: 10);
        var orderId = await customer.OrderAsync(productId, 2);
        api.Gateway.Pay(await PayWithPayOSAsync(customer, orderId));

        var response = await customer.Client.PostAsync($"/api/orders/{orderId}/cancel", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(OrderStatus.Processing, await api.GetOrderStatusAsync(orderId));
        Assert.Equal(PaymentStatus.Paid, (await GetPaymentAsync(orderId)).Status);
        Assert.Equal(8, await api.GetStockAsync(productId));
    }

    [Fact]
    public async Task Creating_a_payment_twice_reuses_the_same_link()
    {
        var customer = await api.CreateUserAsync();
        var orderId = await customer.OrderAsync(await api.CreateProductAsync(stock: 5), 1);

        await Task.WhenAll(Enumerable.Range(0, 3)
            .Select(_ => customer.Client.PostAsync($"/api/payments/payos/{orderId}", null)));

        Assert.Equal(1, await api.QueryAsync(db => db.Payments.CountAsync(x => x.OrderId == orderId)));
    }

    [Fact]
    public async Task Returning_without_paying_does_not_mark_the_order_as_paid()
    {
        var customer = await api.CreateUserAsync();
        var orderId = await customer.OrderAsync(await api.CreateProductAsync(stock: 5), 1);
        await PayWithPayOSAsync(customer, orderId);

        var response = await customer.Client.PostAsync($"/api/payments/{orderId}/return", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(OrderStatus.Pending, await api.GetOrderStatusAsync(orderId));
    }

    [Fact]
    public async Task Expired_payments_cancel_the_order_and_restore_stock()
    {
        var customer = await api.CreateUserAsync();
        var productId = await api.CreateProductAsync(stock: 10);
        var orderId = await customer.OrderAsync(productId, 2);
        await PayWithPayOSAsync(customer, orderId);
        await api.QueryAsync(db => db.Payments
            .Where(x => x.OrderId == orderId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.ExpiredAt, DateTime.UtcNow.AddMinutes(-1))));

        var job = api.Services.GetRequiredService<PaymentCleanupService>();
        await job.RunOnceAsync(CancellationToken.None);
        await job.RunOnceAsync(CancellationToken.None);

        Assert.Equal(OrderStatus.Cancelled, await api.GetOrderStatusAsync(orderId));
        Assert.Equal(10, await api.GetStockAsync(productId));
    }

    [Fact]
    public async Task Webhook_settles_the_order_only_with_a_valid_signature()
    {
        var customer = await api.CreateUserAsync();
        var orderId = await customer.OrderAsync(await api.CreateProductAsync(stock: 5), 1);
        var orderCode = await PayWithPayOSAsync(customer, orderId);
        var anonymous = api.CreateClient();

        var forged = await anonymous.PostAsJsonAsync(
            "/api/payments/payos/webhook", CreateWebhook(orderCode, "forged"));
        Assert.Equal(HttpStatusCode.BadRequest, forged.StatusCode);
        Assert.Equal(OrderStatus.Pending, await api.GetOrderStatusAsync(orderId));

        for (var delivery = 0; delivery < 2; delivery++)
        {
            var genuine = await anonymous.PostAsJsonAsync(
                "/api/payments/payos/webhook", CreateWebhook(orderCode));
            Assert.Equal(HttpStatusCode.OK, genuine.StatusCode);
        }

        Assert.Equal(OrderStatus.Processing, await api.GetOrderStatusAsync(orderId));
        Assert.Equal(PaymentStatus.Paid, (await GetPaymentAsync(orderId)).Status);
    }

    [Fact]
    public async Task Staff_can_only_move_an_order_to_the_next_status()
    {
        var customer = await api.CreateUserAsync();
        var staff = await api.CreateUserAsync("Staff");
        var productId = await api.CreateProductAsync(stock: 5);
        var orderId = await customer.OrderAsync(productId, 1);

        Task<HttpResponseMessage> SetStatus(OrderStatus status) =>
            staff.Client.PutAsJsonAsync($"/api/orders/{orderId}/status", status);

        Assert.Equal(HttpStatusCode.Conflict, (await SetStatus(OrderStatus.Delivered)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await SetStatus(OrderStatus.Processing)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await SetStatus(OrderStatus.Pending)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await SetStatus(OrderStatus.Shipped)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await SetStatus(OrderStatus.Delivered)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await SetStatus(OrderStatus.Completed)).StatusCode);
        Assert.Equal(4, await api.GetStockAsync(productId));
    }

    private async Task<long> PayWithPayOSAsync(TestUser customer, Guid orderId)
    {
        (await customer.Client.PostAsync($"/api/payments/payos/{orderId}", null)).EnsureSuccessStatusCode();
        return (await GetPaymentAsync(orderId)).OrderCode;
    }

    private Task<Payment> GetPaymentAsync(Guid orderId)
        => api.QueryAsync(db => db.Payments.SingleAsync(x => x.OrderId == orderId));

    private Webhook CreateWebhook(long orderCode, string? signature = null)
    {
        var data = new WebhookData
        {
            OrderCode = orderCode,
            Amount = 100_000,
            Description = "test",
            AccountNumber = "1",
            Reference = "ref",
            TransactionDateTime = "2026-01-01 00:00:00",
            Currency = "VND",
            PaymentLinkId = "link",
            Code = "00",
            Description2 = "success"
        };

        var signed = signature ?? api.Services.GetRequiredService<PayOSClient>()
            .Crypto.CreateSignatureFromObject(data, ApiFactory.PayOSChecksumKey);

        return new Webhook
        {
            Code = "00",
            Description = "success",
            Success = true,
            Data = data,
            Signature = signed!
        };
    }
}
