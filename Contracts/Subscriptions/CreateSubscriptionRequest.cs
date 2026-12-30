using System.ComponentModel.DataAnnotations;
using PersonalSubscriptionsAPI.Models;

namespace PersonalSubscriptionsAPI.Contracts.Subscriptions;

public class CreateSubscriptionRequest
{
    [Required]
    [MaxLength(200)]
    public required string Name { get; init; }

    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; init; }

    [MaxLength(3)]
    public string Currency { get; init; } = "EUR";

    [Required]
    public BillingCycle BillingCycle { get; init; }

    [Required]
    public DateOnly NextRenewalDate { get; init; }

    [MaxLength(100)]
    public string? Category { get; init; }

    public bool IsActive { get; init; } = true;

    [MaxLength(2000)]
    public string? Notes { get; init; }
}