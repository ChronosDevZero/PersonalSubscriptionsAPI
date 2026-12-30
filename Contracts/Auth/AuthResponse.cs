namespace PersonalSubscriptionsAPI.Contracts.Auth;

public record AuthResponse(string AccessToken, DateTimeOffset ExpiresAt);