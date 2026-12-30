using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace PersonalSubscriptionsAPI.Tests;

internal static class AuthTestHelper
{
    public static async Task<HttpClient> CreateAuthenticatedClientAsync(
        HttpClient client,
        string? email = null,
        string password = "Password1!")
    {
        email ??= $"user-{Guid.NewGuid():N}@test.local";

        var registerResponse = await client.PostAsJsonAsync("/api/auth/register", new { email, password });
        registerResponse.EnsureSuccessStatusCode();

        var auth = await registerResponse.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(auth);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);
        return client;
    }

    private sealed record AuthResponseDto(string AccessToken, DateTimeOffset ExpiresAt);
}