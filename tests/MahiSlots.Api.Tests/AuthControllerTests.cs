using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using MahiSlots.Core.Interfaces;
using NSubstitute;

namespace MahiSlots.Api.Tests;

[Collection("Integration")]
public sealed class AuthControllerTests
{
    private readonly TestWebApplicationFactory _factory;

    public AuthControllerTests(TestWebApplicationFactory factory) => _factory = factory;

    [Fact]
    public async Task ExchangeGoogle_ValidToken_Returns200WithExactFields()
    {
        _factory.MockAuthService
            .ExchangeGoogleCodeAsync("valid-token", Arg.Any<CancellationToken>())
            .Returns(new GoogleUserInfo("google-sub-1", "player@test.com", "Auth Test Player"));

        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/google/exchange",
            new { idToken = "valid-token" });

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("sessionId").GetString().Should().NotBeNullOrEmpty();
        body.GetProperty("userId").GetString().Should().NotBeNullOrEmpty();
        body.GetProperty("displayName").GetString().Should().Be("Auth Test Player");
    }

    [Fact]
    public async Task ExchangeGoogle_InvalidToken_ReturnsErrorStatus()
    {
        _factory.MockAuthService
            .ExchangeGoogleCodeAsync("bad-token", Arg.Any<CancellationToken>())
            .Returns<GoogleUserInfo>(x => throw new InvalidOperationException("Invalid token"));

        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/google/exchange",
            new { idToken = "bad-token" });

        response.IsSuccessStatusCode.Should().BeFalse();
    }

    [Fact]
    public async Task ExchangeGoogle_SameUserReAuth_ReturnsDifferentSessionId()
    {
        _factory.MockAuthService
            .ExchangeGoogleCodeAsync("reauth-token", Arg.Any<CancellationToken>())
            .Returns(new GoogleUserInfo("google-sub-reauth", "reauth@test.com", "ReAuth User"));

        var client = _factory.CreateClient();

        var response1 = await client.PostAsJsonAsync("/api/auth/google/exchange",
            new { idToken = "reauth-token" });
        var body1 = await response1.Content.ReadFromJsonAsync<JsonElement>();
        var sessionId1 = body1.GetProperty("sessionId").GetString();

        var response2 = await client.PostAsJsonAsync("/api/auth/google/exchange",
            new { idToken = "reauth-token" });
        var body2 = await response2.Content.ReadFromJsonAsync<JsonElement>();
        var sessionId2 = body2.GetProperty("sessionId").GetString();

        sessionId1.Should().NotBe(sessionId2);
    }

    [Fact]
    public async Task ExchangeGoogle_ResponseShape_HasExactFieldSet()
    {
        _factory.MockAuthService
            .ExchangeGoogleCodeAsync("shape-token", Arg.Any<CancellationToken>())
            .Returns(new GoogleUserInfo("google-sub-shape", "shape@test.com", "Shape User"));

        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/google/exchange",
            new { idToken = "shape-token" });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var fields = body.EnumerateObject().Select(p => p.Name).OrderBy(n => n).ToList();
        fields.Should().BeEquivalentTo(new[] { "displayName", "sessionId", "userId" });
    }
}
