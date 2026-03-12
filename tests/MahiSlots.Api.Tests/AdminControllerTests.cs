using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;

namespace MahiSlots.Api.Tests;

[Collection("Integration")]
public sealed class AdminControllerTests
{
    private readonly TestWebApplicationFactory _factory;

    public AdminControllerTests(TestWebApplicationFactory factory) => _factory = factory;

    [Fact]
    public async Task AdjustWallet_AdminPositive_Returns200()
    {
        var adminId = await IntegrationTestHelper.SeedAdminUserAsync(_factory, "Admin Positive");
        var targetId = await IntegrationTestHelper.SeedUserWithWalletAsync(_factory, "Target Positive");
        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, adminId);

        var response = await client.PostAsJsonAsync("/api/admin/wallet-adjustments", new
        {
            targetUserId = targetId,
            amount = 500,
            reason = "Integration test credit"
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("adjustmentId").GetString().Should().NotBeNullOrEmpty();
        body.GetProperty("newBalance").GetInt64().Should().Be(500);
        body.GetProperty("amount").GetInt64().Should().Be(500);
    }

    [Fact]
    public async Task AdjustWallet_AdminNegative_DebitsBalance()
    {
        var adminId = await IntegrationTestHelper.SeedAdminUserAsync(_factory, "Admin Debit");
        var targetId = await IntegrationTestHelper.SeedUserWithWalletAsync(_factory, "Target Debit");
        var targetClient = IntegrationTestHelper.CreateAuthenticatedClient(_factory, targetId);
        await IntegrationTestHelper.TopOffViaApiAsync(targetClient);

        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, adminId);
        var response = await client.PostAsJsonAsync("/api/admin/wallet-adjustments", new
        {
            targetUserId = targetId,
            amount = -200,
            reason = "Integration test debit"
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("newBalance").GetInt64().Should().Be(800);
    }

    [Fact]
    public async Task AdjustWallet_NonAdminUser_ReturnsForbid()
    {
        var playerId = await IntegrationTestHelper.SeedUserWithWalletAsync(_factory, "NonAdmin Adjuster");
        var targetId = await IntegrationTestHelper.SeedUserWithWalletAsync(_factory, "NonAdmin Target");
        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, playerId);

        var response = await client.PostAsJsonAsync("/api/admin/wallet-adjustments", new
        {
            targetUserId = targetId,
            amount = 100,
            reason = "Should fail"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task AdjustWallet_ZeroAmount_Returns400()
    {
        var adminId = await IntegrationTestHelper.SeedAdminUserAsync(_factory, "Admin Zero");
        var targetId = await IntegrationTestHelper.SeedUserWithWalletAsync(_factory, "Target Zero");
        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, adminId);

        var response = await client.PostAsJsonAsync("/api/admin/wallet-adjustments", new
        {
            targetUserId = targetId,
            amount = 0,
            reason = "Zero adjustment"
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task AdjustWallet_NoAuth_Returns401()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/admin/wallet-adjustments", new
        {
            targetUserId = Guid.NewGuid(),
            amount = 100,
            reason = "No auth"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task AdjustWallet_ResponseShape_HasExactFields()
    {
        var adminId = await IntegrationTestHelper.SeedAdminUserAsync(_factory, "Admin Shape");
        var targetId = await IntegrationTestHelper.SeedUserWithWalletAsync(_factory, "Target Shape");
        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, adminId);

        var response = await client.PostAsJsonAsync("/api/admin/wallet-adjustments", new
        {
            targetUserId = targetId,
            amount = 100,
            reason = "Shape test"
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var fields = body.EnumerateObject().Select(p => p.Name).OrderBy(n => n).ToList();
        fields.Should().BeEquivalentTo(new[] { "adjustmentId", "amount", "newBalance" });
    }

    [Fact]
    public async Task Reconciliation_Returns200WithFields()
    {
        var adminId = await IntegrationTestHelper.SeedAdminUserAsync(_factory, "Admin Recon");
        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, adminId);

        var response = await client.PostAsync("/api/admin/reconciliation", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("totalWallets").ValueKind.Should().Be(JsonValueKind.Number);
        body.GetProperty("mismatchCount").ValueKind.Should().Be(JsonValueKind.Number);
        body.GetProperty("mismatches").ValueKind.Should().Be(JsonValueKind.Array);
    }

    [Fact]
    public async Task Reconciliation_ResponseShape_HasExactFields()
    {
        var adminId = await IntegrationTestHelper.SeedAdminUserAsync(_factory, "Admin ReconShape");
        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, adminId);

        var response = await client.PostAsync("/api/admin/reconciliation", null);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        var fields = body.EnumerateObject().Select(p => p.Name).OrderBy(n => n).ToList();
        fields.Should().BeEquivalentTo(new[] { "mismatchCount", "mismatches", "totalWallets" });
    }

    [Fact]
    public async Task Reconciliation_NoAuth_Returns401()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsync("/api/admin/reconciliation", null);
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Reconciliation_ConsistentData_ZeroMismatches()
    {
        // Seed user with wallet, top off (creates consistent ledger)
        var adminId = await IntegrationTestHelper.SeedAdminUserAsync(_factory, "Admin ConsistentRecon");
        var userId = await IntegrationTestHelper.SeedUserWithWalletAsync(_factory, "ConsistentRecon User");
        var userClient = IntegrationTestHelper.CreateAuthenticatedClient(_factory, userId);
        await IntegrationTestHelper.TopOffViaApiAsync(userClient);

        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, adminId);
        var response = await client.PostAsync("/api/admin/reconciliation", null);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("mismatchCount").GetInt32().Should().Be(0);
    }
}
