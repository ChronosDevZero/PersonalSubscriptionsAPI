using PersonalSubscriptionsAPI.Models;

namespace PersonalSubscriptionsAPI.Contracts.Subscriptions;

public record SubscriptionResponse(
    Guid Id,
    string Name,
    decimal Amount,
    string Currency,
    BillingCycle BillingCycle,
    DateOnly NextRenewalDate,
    string? Category,
    bool IsActive,
    string? Notes,
    DateTimeOffset CreatedAt)
{
    public static SubscriptionResponse FromEntity(Subscription entity) =>
        new(
            entity.Id,
            entity.Name,
            entity.Amount,
            entity.Currency,
            entity.BillingCycle,
            entity.NextRenewalDate,
            entity.Category,
            entity.IsActive,
            entity.Notes,
            entity.CreatedAt);
}