using PersonalSubscriptionsAPI.Models;

namespace PersonalSubscriptionsAPI.Services;

public interface IJwtTokenService
{
    AuthTokenResult CreateAccessToken(AppUser user);
}

public sealed record AuthTokenResult(string AccessToken, DateTimeOffset ExpiresAt);