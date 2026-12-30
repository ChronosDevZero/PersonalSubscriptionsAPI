# Deferred work (track what Program.cs implies but we have not built yet)

**Purpose:** When current arcs are done, use this as a checklist of “wired but empty” or missing pieces.

| Item | Current state | Likely arc / task |
|------|----------------|-------------------|
| **Authentication** | JWT bearer + register/login shipped | Done arc 3 task 1 |
| **Authorization rules** | `[Authorize]` on subscriptions | Done arc 3 task 2 |
| **HTTPS in production** | Dev cert + `UseHttpsRedirection()` only | Deploy/README notes, HSTS in non-Dev |
| **OpenAPI UI** | `MapOpenApi()` only — JSON spec, no Scalar/Swagger UI page | Optional polish task |
| **Multi-user data** | — | `UserId` + scoped queries (arc 3 task 2) |
| **Summary / reporting** | No aggregate endpoints | Later feature arc |

Update this file when an item is shipped or when a new arc adds another placeholder.