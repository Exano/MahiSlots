using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;

namespace MahiSlots.Api.Tests;

[Collection("Integration")]
public sealed class SpinsControllerTests
{
    private readonly TestWebApplicationFactory _factory;

    public SpinsControllerTests(TestWebApplicationFactory factory) => _factory = factory;

    private async Task<(HttpClient Client, Guid UserId)> CreateFundedUserAsync(string name = "Spin User")
    {
        var userId = await IntegrationTestHelper.SeedUserWithWalletAsync(_factory, name);
        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, userId);
        await IntegrationTestHelper.TopOffViaApiAsync(client);
        return (client, userId);
    }

    [Fact]
    public async Task ExecuteSpin_ValidRequest_Returns200WithAllFields()
    {
        var (client, _) = await CreateFundedUserAsync("SpinAll User");
        var response = await client.PostAsJsonAsync("/api/spins", new
        {
            machineId = "classic-v1",
            wagerAmount = 100,
            idempotencyKey = Guid.NewGuid().ToString()
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("spinId").GetString().Should().NotBeNullOrEmpty();
        body.GetProperty("status").GetString().Should().NotBeNullOrEmpty();
        body.GetProperty("walletBalance").ValueKind.Should().Be(JsonValueKind.Number);
        body.GetProperty("wagerAmount").GetInt64().Should().Be(100);
        body.GetProperty("totalWinAmount").ValueKind.Should().Be(JsonValueKind.Number);
        body.GetProperty("freeSpinsAwarded").ValueKind.Should().Be(JsonValueKind.Number);
        body.GetProperty("remainingFreeSpins").ValueKind.Should().Be(JsonValueKind.Number);
        body.GetProperty("gameConfigVersion").GetString().Should().NotBeNullOrEmpty();
        body.TryGetProperty("grid", out _).Should().BeTrue();
        body.TryGetProperty("winningPaylines", out _).Should().BeTrue();
        body.TryGetProperty("jackpotSnapshot", out _).Should().BeTrue();
    }

    [Fact]
    public async Task ExecuteSpin_PaylineShape_HasCorrectFields()
    {
        // Run multiple spins to find one with a win
        var (client, _) = await CreateFundedUserAsync("PaylineShape User");

        JsonElement? payline = null;
        for (int i = 0; i < 50 && payline is null; i++)
        {
            var resp = await client.PostAsJsonAsync("/api/spins", new
            {
                machineId = "classic-v1",
                wagerAmount = 25,
                idempotencyKey = Guid.NewGuid().ToString()
            });
            var body = await resp.Content.ReadFromJsonAsync<JsonElement>();
            var paylines = body.GetProperty("winningPaylines");
            if (paylines.ValueKind == JsonValueKind.Array && paylines.GetArrayLength() > 0)
                payline = paylines[0];
        }

        // If we found a win, validate shape
        if (payline is not null)
        {
            var p = payline.Value;
            p.TryGetProperty("lineNumber", out _).Should().BeTrue();
            p.TryGetProperty("amount", out _).Should().BeTrue();
            p.TryGetProperty("positions", out _).Should().BeTrue();
            p.TryGetProperty("symbol", out _).Should().BeTrue();
            p.TryGetProperty("matchCount", out _).Should().BeTrue();
        }
    }

    [Fact]
    public async Task ExecuteSpin_GridSymbols_AreStringsNotIntegers()
    {
        var (client, _) = await CreateFundedUserAsync("GridEnum User");
        var response = await client.PostAsJsonAsync("/api/spins", new
        {
            machineId = "classic-v1",
            wagerAmount = 25,
            idempotencyKey = Guid.NewGuid().ToString()
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var grid = body.GetProperty("grid");
        grid.ValueKind.Should().Be(JsonValueKind.Array);

        var firstReel = grid[0];
        firstReel[0].ValueKind.Should().Be(JsonValueKind.String,
            "grid symbols should be serialized as strings, not integers");
    }

    [Fact]
    public async Task ExecuteSpin_InsufficientBalance_Returns422()
    {
        var userId = await IntegrationTestHelper.SeedUserWithWalletAsync(_factory, "Broke User");
        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, userId);
        // No top-off — balance is 0

        var response = await client.PostAsJsonAsync("/api/spins", new
        {
            machineId = "classic-v1",
            wagerAmount = 100,
            idempotencyKey = Guid.NewGuid().ToString()
        });

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("errorCode").GetString().Should().Be("INSUFFICIENT_BALANCE");
    }

    [Fact]
    public async Task ExecuteSpin_ZeroWager_Returns400()
    {
        var (client, _) = await CreateFundedUserAsync("ZeroWager User");
        var response = await client.PostAsJsonAsync("/api/spins", new
        {
            machineId = "classic-v1",
            wagerAmount = 0,
            idempotencyKey = Guid.NewGuid().ToString()
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ExecuteSpin_ExcessiveWager_Returns400()
    {
        var (client, _) = await CreateFundedUserAsync("OverWager User");
        var response = await client.PostAsJsonAsync("/api/spins", new
        {
            machineId = "classic-v1",
            wagerAmount = 10001,
            idempotencyKey = Guid.NewGuid().ToString()
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ExecuteSpin_MissingMachineId_Returns400()
    {
        var (client, _) = await CreateFundedUserAsync("NoMachine User");
        var response = await client.PostAsJsonAsync("/api/spins", new
        {
            machineId = "",
            wagerAmount = 100,
            idempotencyKey = Guid.NewGuid().ToString()
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ExecuteSpin_NoAuth_Returns401()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/spins", new
        {
            machineId = "classic-v1",
            wagerAmount = 100,
            idempotencyKey = Guid.NewGuid().ToString()
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ExecuteSpin_Idempotency_ReturnsSameSpinId()
    {
        var (client, _) = await CreateFundedUserAsync("Idempotent User");
        var key = Guid.NewGuid().ToString();

        var response1 = await client.PostAsJsonAsync("/api/spins", new
        {
            machineId = "classic-v1",
            wagerAmount = 25,
            idempotencyKey = key
        });
        var body1 = await response1.Content.ReadFromJsonAsync<JsonElement>();
        var spinId1 = body1.GetProperty("spinId").GetString();

        var response2 = await client.PostAsJsonAsync("/api/spins", new
        {
            machineId = "classic-v1",
            wagerAmount = 25,
            idempotencyKey = key
        });
        var body2 = await response2.Content.ReadFromJsonAsync<JsonElement>();
        var spinId2 = body2.GetProperty("spinId").GetString();

        spinId1.Should().Be(spinId2);
    }

    [Fact]
    public async Task GetHistory_ValidRequest_ReturnsItemsArray()
    {
        var (client, _) = await CreateFundedUserAsync("History User");

        // Create a spin first
        await client.PostAsJsonAsync("/api/spins", new
        {
            machineId = "classic-v1",
            wagerAmount = 25,
            idempotencyKey = Guid.NewGuid().ToString()
        });

        var response = await client.GetAsync("/api/spins/history?limit=10");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("items").ValueKind.Should().Be(JsonValueKind.Array);
        body.GetProperty("items").GetArrayLength().Should().BeGreaterThan(0);
        body.TryGetProperty("hasMore", out _).Should().BeTrue();

        var item = body.GetProperty("items")[0];
        item.GetProperty("spinId").GetString().Should().NotBeNullOrEmpty();
        item.GetProperty("machineId").GetString().Should().NotBeNullOrEmpty();
        item.GetProperty("wagerAmount").ValueKind.Should().Be(JsonValueKind.Number);
        item.GetProperty("totalWinAmount").ValueKind.Should().Be(JsonValueKind.Number);
        item.GetProperty("status").GetString().Should().NotBeNullOrEmpty();
        item.GetProperty("createdAt").GetString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetHistory_NoAuth_Returns401()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/spins/history");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetHistory_InvalidLimit_Returns400()
    {
        var userId = await IntegrationTestHelper.SeedUserWithWalletAsync(_factory, "BadLimit User");
        var client = IntegrationTestHelper.CreateAuthenticatedClient(_factory, userId);

        var response = await client.GetAsync("/api/spins/history?limit=0");
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
