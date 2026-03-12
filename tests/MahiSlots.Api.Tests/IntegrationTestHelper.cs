using System.Net.Http.Json;
using MahiSlots.Core.Entities;
using MahiSlots.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace MahiSlots.Api.Tests;

internal static class IntegrationTestHelper
{
    public static async Task<Guid> SeedUserWithWalletAsync(
        TestWebApplicationFactory factory, string displayName = "Test User")
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = User.Create(displayName);
        db.Users.Add(user);
        db.Wallets.Add(Wallet.Create(user.Id));
        await db.SaveChangesAsync();
        return user.Id;
    }

    public static async Task<Guid> SeedAdminUserAsync(
        TestWebApplicationFactory factory, string displayName = "Admin User")
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = User.Create(displayName);
        user.PromoteToAdmin();
        db.Users.Add(user);
        db.Wallets.Add(Wallet.Create(user.Id));
        await db.SaveChangesAsync();
        return user.Id;
    }

    public static HttpClient CreateAuthenticatedClient(
        TestWebApplicationFactory factory, Guid userId)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.TestUserIdHeader, userId.ToString());
        return client;
    }

    public static async Task TopOffViaApiAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/api/wallet/top-off",
            new { idempotencyKey = Guid.NewGuid().ToString() });
        response.EnsureSuccessStatusCode();
    }
}
