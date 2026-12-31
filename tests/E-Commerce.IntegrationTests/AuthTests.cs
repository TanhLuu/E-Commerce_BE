using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace E_Commerce.IntegrationTests;

public class AuthTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private const string NewPassword = "Another-password-456!";

    [Fact]
    public async Task Refresh_token_cannot_reset_a_password()
    {
        var user = await api.CreateUserAsync();

        var response = await user.Client.PostAsJsonAsync(
            "/api/auth/reset-password",
            new { token = user.Tokens.RefreshToken, newPassword = NewPassword });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await api.LoginAsync(user.Id, user.Email);
    }

    [Fact]
    public async Task Reset_token_works_once_only_for_resetting_and_ends_every_session()
    {
        var user = await api.CreateUserAsync();
        (await user.Client.PostAsJsonAsync("/api/auth/forgot-password", new { email = user.Email }))
            .EnsureSuccessStatusCode();
        var body = api.Emails.Sent.Last(x => x.To == user.Email).Body;
        var token = Uri.UnescapeDataString(Regex.Match(body, @"token=(\S+)").Groups[1].Value);

        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(user, token)).StatusCode);

        Task<HttpResponseMessage> Reset() => user.Client.PostAsJsonAsync(
            "/api/auth/reset-password", new { token, newPassword = NewPassword });

        Assert.Equal(HttpStatusCode.NoContent, (await Reset()).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await Reset()).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(user, user.Tokens.RefreshToken)).StatusCode);
        await api.LoginAsync(user.Id, user.Email, NewPassword);
    }

    [Fact]
    public async Task Refresh_token_is_rotated_and_never_stored_in_plain_text()
    {
        var user = await api.CreateUserAsync();

        Assert.False(await api.QueryAsync(db => db.AuthTokens.AnyAsync(x =>
            x.RefreshToken == user.Tokens.RefreshToken || x.AccessToken == user.Tokens.AccessToken)));

        Assert.Equal(HttpStatusCode.OK, (await RefreshAsync(user, user.Tokens.RefreshToken)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(user, user.Tokens.RefreshToken)).StatusCode);
    }

    [Fact]
    public async Task Forgot_password_answers_the_same_for_unknown_emails_and_smtp_failures()
    {
        var user = await api.CreateUserAsync();
        var unknown = await user.Client.PostAsJsonAsync(
            "/api/auth/forgot-password", new { email = "nobody@test.local" });

        api.Emails.Fail = true;
        try
        {
            var known = await user.Client.PostAsJsonAsync(
                "/api/auth/forgot-password", new { email = user.Email });

            Assert.Equal(unknown.StatusCode, known.StatusCode);
            Assert.Equal(
                await unknown.Content.ReadAsStringAsync(),
                await known.Content.ReadAsStringAsync());
        }
        finally
        {
            api.Emails.Fail = false;
        }
    }

    [Fact]
    public async Task Registration_can_be_repeated_after_the_email_failed()
    {
        var client = api.CreateClient();
        var request = new { email = $"{Guid.NewGuid():N}@test.local", fullName = "New User" };

        api.Emails.Fail = true;
        try
        {
            var failed = await client.PostAsJsonAsync("/api/users/register", request);
            Assert.Equal(HttpStatusCode.ServiceUnavailable, failed.StatusCode);
        }
        finally
        {
            api.Emails.Fail = false;
        }

        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync("/api/users/register", request)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync("/api/users/register", request)).StatusCode);
    }

    [Fact]
    public async Task Changing_only_the_name_keeps_the_email_usable()
    {
        var user = await api.CreateUserAsync();

        (await user.Client.PutAsJsonAsync("/api/users/profile", new { fullName = "Renamed" }))
            .EnsureSuccessStatusCode();

        var again = await api.LoginAsync(user.Id, user.Email);
        Assert.Contains("Renamed", await again.Client.GetStringAsync("/api/users/me"));
    }

    [Fact]
    public async Task Admin_comes_from_configuration()
    {
        await api.LoginAsync(Guid.Empty, ApiFactory.AdminEmail);

        var oldDefault = await api.CreateClient().PostAsJsonAsync(
            "/api/auth/login", new { email = "admin@system.com", password = "any-password-at-all" });
        Assert.Equal(HttpStatusCode.Unauthorized, oldDefault.StatusCode);
    }

    private static Task<HttpResponseMessage> RefreshAsync(TestUser user, string refreshToken)
        => user.Client.PostAsJsonAsync("/api/auth/refresh-token", new { refreshToken });
}
