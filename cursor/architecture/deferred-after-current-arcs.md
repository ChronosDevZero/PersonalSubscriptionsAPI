# Deferred work (track what Program.cs implies but we have not built yet)

**Purpose:** When current arcs are done, use this as a checklist of “wired but empty” or missing pieces.

| Item | Current state | Likely arc / task |
|------|----------------|-------------------|
| **Authentication** | `UseAuthorization()` in `Program.cs` but **no** `AddAuthentication()`, no JWT, no users | Auth arc: Identity or JWT, `[Authorize]`, policies |
| **Authorization rules** | No `[Authorize]` on controllers; all endpoints are public | Same arc: protect `/api/subscriptions` |
| **HTTPS in production** | Dev cert + `UseHttpsRedirection()` only | Deploy/README notes, HSTS in non-Dev |
| **OpenAPI UI** | `MapOpenApi()` only — JSON spec, no Scalar/Swagger UI page | Optional polish task |
| **Multi-user data** | Subscriptions not scoped to a user id | After auth: filter by `UserId` |
| **Summary / reporting** | No aggregate endpoints | Later feature arc |

Update this file when an item is shipped or when a new arc adds another placeholder.