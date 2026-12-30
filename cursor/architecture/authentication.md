# Authentication & authorization

**Last updated:** 2026-12-30

## Shipped (arc 3)

JWT register/login, `[Authorize]` on subscriptions, `UserId` scoping, integration tests + README. Signing key: `Jwt:SigningKey` (user secrets in non-Dev).

## Design reference

| Piece | Choice |
|-------|--------|
| Scheme | **JWT Bearer** (`Microsoft.AspNetCore.Authentication.JwtBearer`) |
| Users | `AppUser` table — id, unique email (or username), password hash |
| Passwords | `PasswordHasher<AppUser>` (built-in; no plaintext storage) |
| Token issuance | Register + login endpoints return access token (short-lived) |
| Config | `Jwt` section in config; **signing key in user secrets** locally, env in deploy |
| Authorization | `[Authorize]` on `SubscriptionsController`; anonymous auth endpoints + health |
| Data isolation | `Subscription.UserId` FK; all queries filtered by current user id |

## Pipeline (after arc 3)

```text
Request → Authentication (validate JWT) → Authorization ([Authorize]) → Controller
```

`Program.cs` today calls `UseAuthorization()` only; this arc adds `AddAuthentication().AddJwtBearer(...)` and `UseAuthentication()` **before** `UseAuthorization()`.

## Testing

`CustomWebApplicationFactory` registers same auth, uses test `Jwt` settings from in-memory config, helper to register user + obtain token for `HttpClient.DefaultRequestHeaders.Authorization`.

## Out of scope (later)

- Refresh tokens, email confirmation, password reset
- ASP.NET Core Identity with cookies
- Role-based policies beyond “authenticated user owns row”