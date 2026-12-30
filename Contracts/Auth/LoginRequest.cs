using System.ComponentModel.DataAnnotations;

namespace PersonalSubscriptionsAPI.Contracts.Auth;

public class LoginRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(320)]
    public required string Email { get; init; }

    [Required]
    public required string Password { get; init; }
}