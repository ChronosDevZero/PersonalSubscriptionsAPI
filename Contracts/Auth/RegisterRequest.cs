using System.ComponentModel.DataAnnotations;

namespace PersonalSubscriptionsAPI.Contracts.Auth;

public class RegisterRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(320)]
    public required string Email { get; init; }

    [Required]
    [MinLength(8)]
    [MaxLength(100)]
    public required string Password { get; init; }
}