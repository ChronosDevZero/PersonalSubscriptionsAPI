using System.ComponentModel.DataAnnotations;

namespace PersonalSubscriptionsAPI.Options;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; init; } = "PersonalSubscriptionsAPI";

    [Required]
    public string Audience { get; init; } = "PersonalSubscriptionsAPI";

    [Required]
    [MinLength(32)]
    public string SigningKey { get; init; } = string.Empty;

    [Range(1, 1440)]
    public int ExpirationMinutes { get; init; } = 60;
}