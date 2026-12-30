using System.Net;
using System.Net.Http.Json;
using PersonalSubscriptionsAPI.Models;

namespace PersonalSubscriptionsAPI.Tests;

public class SubscriptionsEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public SubscriptionsEndpointTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateGetUpdateDelete_Subscription_ReturnsExpectedStatuses()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/subscriptions", new
        {
            name = "Netflix",
            amount = 15.99m,
            currency = "EUR",
            billingCycle = BillingCycle.Monthly,
            nextRenewalDate = new DateOnly(2026, 2, 1),
            category = "Streaming",
            isActive = true,
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<SubscriptionDto>();
        Assert.NotNull(created);
        Assert.NotEqual(Guid.Empty, created.Id);

        var getResponse = await _client.GetAsync($"/api/subscriptions/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var updateResponse = await _client.PutAsJsonAsync($"/api/subscriptions/{created.Id}", new
        {
            name = "Netflix Premium",
            amount = 19.99m,
            currency = "EUR",
            billingCycle = BillingCycle.Monthly,
            nextRenewalDate = new DateOnly(2026, 3, 1),
            category = "Streaming",
            isActive = true,
        });
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var deleteResponse = await _client.DeleteAsync($"/api/subscriptions/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var afterDelete = await _client.GetAsync($"/api/subscriptions/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }

    [Fact]
    public async Task Create_WithInvalidAmount_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/api/subscriptions", new
        {
            name = "Bad",
            amount = 0m,
            currency = "EUR",
            billingCycle = BillingCycle.Monthly,
            nextRenewalDate = new DateOnly(2026, 1, 1),
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private sealed record SubscriptionDto(Guid Id, string Name);
}