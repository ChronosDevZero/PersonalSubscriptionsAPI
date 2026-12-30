using System.ComponentModel.DataAnnotations;

namespace PersonalSubscriptionsAPI.Models;

public class Subscription
{
    public Guid Id { get; set; }

    [MaxLength(200)]
    public required string Name { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [MaxLength(3)]
    public string Currency { get; set; } = "EUR";

    public BillingCycle BillingCycle { get; set; }

    public DateOnly NextRenewalDate { get; set; }

    [MaxLength(100)]
    public string? Category { get; set; }

    public bool IsActive { get; set; } = true;

    [MaxLength(2000)]
    public string? Notes { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public Guid UserId { get; set; }

    public AppUser? User { get; set; }
}