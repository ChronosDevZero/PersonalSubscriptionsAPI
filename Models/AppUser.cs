using System.ComponentModel.DataAnnotations;

namespace PersonalSubscriptionsAPI.Models;

public class AppUser
{
    public Guid Id { get; set; }

    [MaxLength(320)]
    public required string Email { get; set; }

    public required string PasswordHash { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}