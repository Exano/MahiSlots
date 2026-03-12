using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using MahiSlots.Core.Entities;
using MahiSlots.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace MahiSlots.Api.Tests;

[Collection("Integration")]
public sealed class MeControllerTests
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public MeControllerTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetMe_WithoutAuth_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/me");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetMe_WithValidSession_ReturnsProfile()
    {
        // Seed a user and wallet
        Guid userId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var user = User.Create("Integration Test User");
            userId = user.Id;
            db.Users.Add(user);

            var wallet = Wallet.Create(userId);
            db.Wallets.Add(wallet);

            await db.SaveChangesAsync();
        }

        _client.DefaultRequestHeaders.Add(TestAuthHandler.TestUserIdHeader, userId.ToString());

        var response = await _client.GetAsync("/api/me");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<MeResponse>();
        body.Should().NotBeNull();
        body!.DisplayName.Should().Be("Integration Test User");
        body.WalletBalance.Should().Be(0);
        body.CanTopOff.Should().BeTrue();
    }
}

internal sealed record MeResponse(
    Guid UserId, string DisplayName, string Role, long WalletBalance, bool CanTopOff);
