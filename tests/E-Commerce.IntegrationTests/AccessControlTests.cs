using System.Net;
using System.Net.Http.Json;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Enums;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace E_Commerce.IntegrationTests;

public class AccessControlTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Customer_cannot_read_pay_or_cancel_another_customers_order()
    {
        var owner = await api.CreateUserAsync();
        var other = await api.CreateUserAsync();
        var staff = await api.CreateUserAsync("Staff");
        var orderId = await owner.OrderAsync(await api.CreateProductAsync(stock: 5), 1);

        Assert.Equal(HttpStatusCode.NotFound, (await other.Client.GetAsync($"/api/orders/{orderId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.Client.PostAsync($"/api/orders/{orderId}/cancel", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.Client.PostAsync($"/api/payments/payos/{orderId}", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.Client.PostAsync($"/api/payments/{orderId}/return", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await other.Client.GetAsync("/api/orders/admin")).StatusCode);

        Assert.Equal(HttpStatusCode.OK, (await owner.Client.GetAsync($"/api/orders/{orderId}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await staff.Client.GetAsync($"/api/orders/{orderId}")).StatusCode);
        Assert.Equal(OrderStatus.Pending, await api.GetOrderStatusAsync(orderId));
    }

    [Fact]
    public async Task Cart_ignores_a_customer_id_sent_by_the_client()
    {
        var victim = await api.CreateUserAsync();
        var attacker = await api.CreateUserAsync();
        var productId = await api.CreateProductAsync(stock: 5);

        var response = await attacker.Client.PostAsJsonAsync(
            "/api/cart/items", new { customerId = victim.Id, productId, quantity = 1 });

        response.EnsureSuccessStatusCode();
        Assert.False(await api.QueryAsync(db => db.Carts.AnyAsync(x => x.CustomerId == victim.Id)));
        Assert.True(await api.QueryAsync(db => db.Carts.AnyAsync(x => x.CustomerId == attacker.Id)));
    }

    [Fact]
    public async Task Chat_messages_are_visible_only_to_participants_and_admins()
    {
        var customer = await api.CreateUserAsync();
        var outsider = await api.CreateUserAsync();
        var assigned = await api.CreateUserAsync("Staff");
        var otherStaff = await api.CreateUserAsync("Staff");
        var admin = await api.CreateUserAsync("Admin");
        var conversationId = await CreateConversationAsync(customer.Id, assigned.Id);

        async Task<HttpStatusCode> ReadAs(TestUser user) =>
            (await user.Client.GetAsync($"/api/chat/conversations/{conversationId}/messages")).StatusCode;

        Assert.Equal(HttpStatusCode.OK, await ReadAs(customer));
        Assert.Equal(HttpStatusCode.OK, await ReadAs(assigned));
        Assert.Equal(HttpStatusCode.OK, await ReadAs(admin));
        Assert.Equal(HttpStatusCode.Forbidden, await ReadAs(outsider));
        Assert.Equal(HttpStatusCode.Forbidden, await ReadAs(otherStaff));
    }

    [Fact]
    public async Task Chat_hub_requires_a_token_and_checks_the_conversation()
    {
        var customer = await api.CreateUserAsync();
        var outsider = await api.CreateUserAsync();
        var conversationId = await CreateConversationAsync(customer.Id, null);

        var anonymous = await api.CreateClient().PostAsync("/hubs/chat/negotiate?negotiateVersion=1", null);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);

        await using var allowed = await ConnectAsync(customer);
        await allowed.InvokeAsync("JoinConversation", conversationId);

        await using var refused = await ConnectAsync(outsider);
        await Assert.ThrowsAsync<HubException>(
            () => refused.InvokeAsync("JoinConversation", conversationId));
    }

    private async Task<HubConnection> ConnectAsync(TestUser user)
    {
        var connection = new HubConnectionBuilder()
            .WithUrl(new Uri(api.Server.BaseAddress, "hubs/chat"), options =>
            {
                options.HttpMessageHandlerFactory = _ => api.Server.CreateHandler();
                options.Transports = Microsoft.AspNetCore.Http.Connections.HttpTransportType.LongPolling;
                options.AccessTokenProvider = () => Task.FromResult<string?>(user.Tokens.AccessToken);
            })
            .Build();

        await connection.StartAsync();
        return connection;
    }

    private async Task<Guid> CreateConversationAsync(Guid customerId, Guid? staffId)
    {
        var conversation = new Conversation
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            AssignedStaffId = staffId,
            Status = ConversationStatus.Open,
            CreatedAt = DateTime.UtcNow
        };

        await api.QueryAsync(async db =>
        {
            db.Conversations.Add(conversation);
            return await db.SaveChangesAsync();
        });

        return conversation.Id;
    }
}
