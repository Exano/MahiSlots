using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;

namespace MahiSlots.Api.Tests;

[Collection("Integration")]
public sealed class JackpotControllerTests
{
    private readonly TestWebApplicationFactory _factory;

    public JackpotControllerTests(TestWebApplicationFactory factory) => _factory = factory;

    [Fact]
    public async Task GetJackpot_Returns200WithFields()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/jackpot");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("currentValue").ValueKind.Should().Be(JsonValueKind.Number);
        body.GetProperty("updatedAt").GetString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetJackpot_ResponseShape_HasExactFields()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/jackpot");

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var fields = body.EnumerateObject().Select(p => p.Name).OrderBy(n => n).ToList();
        fields.Should().BeEquivalentTo(new[] { "currentValue", "updatedAt" });
    }

    [Fact]
    public async Task GetJackpot_NoAuth_StillReturns200()
    {
        var client = _factory.CreateClient();
        // No auth header
        var response = await client.GetAsync("/api/jackpot");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
