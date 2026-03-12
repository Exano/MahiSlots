using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using MahiSlots.Core.Entities;
using MahiSlots.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace MahiSlots.Api.Tests;

[Collection("Integration")]
public sealed class WalletControllerTests
{
    private readonly TestWebApplicationFactory _factory;

    public WalletControllerTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task TopOff_WithValidSession_ReturnsNewBalance()
    {
        var client = _factory.CreateClient();

        Guid userId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var user = User.Create("TopOff Test User");
            userId = user.Id;
            db.Users.Add(user);
            db.Wallets.Add(Wallet.Create(userId));
            await db.SaveChangesAsync();
        }

        client.DefaultRequestHeaders.Add(TestAuthHandler.TestUserIdHeader, userId.ToString());

        var response = await client.PostAsJsonAsync("/api/wallet/top-off",
            new { idempotencyKey = Guid.NewGuid().ToString() });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<TopOffResponse>();
        body.Should().NotBeNull();
        body!.NewBalance.Should().Be(1000);
        body.AmountAdded.Should().Be(1000);
    }

    [Fact]
    public async Task TopOff_WithoutAuth_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/wallet/top-off",
            new { idempotencyKey = "key-1" });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task TopOff_Idempotency_PreventsDuplicateCredits()
    {
        var userId = await IntegrationTestHelper.SeedUserWithWalletAsync(_factory, "Idempotent TopOff User");
        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, userId);
        var key = Guid.NewGuid().ToString();

        var response1 = await client.PostAsJsonAsync("/api/wallet/top-off", new { idempotencyKey = key });
        var body1 = await response1.Content.ReadFromJsonAsync<JsonElement>();
        var balance1 = body1.GetProperty("newBalance").GetInt64();

        var response2 = await client.PostAsJsonAsync("/api/wallet/top-off", new { idempotencyKey = key });
        var body2 = await response2.Content.ReadFromJsonAsync<JsonElement>();
        var balance2 = body2.GetProperty("newBalance").GetInt64();

        balance1.Should().Be(balance2);
    }

    [Fact]
    public async Task TopOff_WhenBalanceAboveThreshold_Fails()
    {
        var userId = await IntegrationTestHelper.SeedUserWithWalletAsync(_factory, "RichTopOff User");
        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, userId);

        // First top-off succeeds (balance = 0 → 1000)
        await IntegrationTestHelper.TopOffViaApiAsync(client);

        // Second top-off should fail since balance (1000) >= 200
        var response = await client.PostAsJsonAsync("/api/wallet/top-off",
            new { idempotencyKey = Guid.NewGuid().ToString() });

        response.IsSuccessStatusCode.Should().BeFalse();
    }

    [Fact]
    public async Task GetLedger_ValidRequest_ReturnsItemsWithCorrectFields()
    {
        var userId = await IntegrationTestHelper.SeedUserWithWalletAsync(_factory, "Ledger User");
        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, userId);
        await IntegrationTestHelper.TopOffViaApiAsync(client);

        var response = await client.GetAsync("/api/wallet/ledger?limit=10");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("items").ValueKind.Should().Be(JsonValueKind.Array);
        body.GetProperty("items").GetArrayLength().Should().BeGreaterThan(0);
        body.TryGetProperty("hasMore", out _).Should().BeTrue();

        var item = body.GetProperty("items")[0];
        item.GetProperty("ledgerEntryId").GetString().Should().NotBeNullOrEmpty();
        item.GetProperty("eventType").GetString().Should().NotBeNullOrEmpty();
        item.GetProperty("amount").ValueKind.Should().Be(JsonValueKind.Number);
        item.GetProperty("balanceBefore").ValueKind.Should().Be(JsonValueKind.Number);
        item.GetProperty("balanceAfter").ValueKind.Should().Be(JsonValueKind.Number);
        item.TryGetProperty("spinId", out _).Should().BeTrue();
        item.GetProperty("createdAt").GetString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetLedger_ResponseShape_HasExactFields()
    {
        var userId = await IntegrationTestHelper.SeedUserWithWalletAsync(_factory, "LedgerShape User");
        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, userId);
        await IntegrationTestHelper.TopOffViaApiAsync(client);

        var response = await client.GetAsync("/api/wallet/ledger?limit=10");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        var topFields = body.EnumerateObject().Select(p => p.Name).OrderBy(n => n).ToList();
        topFields.Should().BeEquivalentTo(new[] { "hasMore", "items" });

        var itemFields = body.GetProperty("items")[0]
            .EnumerateObject().Select(p => p.Name).OrderBy(n => n).ToList();
        itemFields.Should().BeEquivalentTo(new[]
        {
            "amount", "balanceAfter", "balanceBefore", "createdAt",
            "eventType", "ledgerEntryId", "spinId"
        });
    }

    [Fact]
    public async Task GetLedger_NoAuth_Returns401()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/wallet/ledger");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetLedger_InvalidLimit_Returns400()
    {
        var userId = await IntegrationTestHelper.SeedUserWithWalletAsync(_factory, "BadLimitLedger User");
        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, userId);

        var response = await client.GetAsync("/api/wallet/ledger?limit=0");
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetLedger_Pagination_WithBefore()
    {
        var userId = await IntegrationTestHelper.SeedUserWithWalletAsync(_factory, "LedgerPagination User");
        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, userId);
        await IntegrationTestHelper.TopOffViaApiAsync(client);

        // Use a future date as "before" — should return the entry
        var response = await client.GetAsync("/api/wallet/ledger?limit=10&before=2099-01-01T00:00:00Z");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("items").GetArrayLength().Should().BeGreaterThan(0);
    }
}

internal sealed record TopOffResponse(long NewBalance, long AmountAdded);
