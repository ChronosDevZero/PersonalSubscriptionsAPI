# ASP.NET Core request pipeline (this API)

Project-specific glossary + how a request flows. Read with `Program.cs` open.

---

## MVC — what it means here

**MVC** = **Model–View–Controller**.

| Piece | Classic web app | **Your API** |
|-------|-------------------|--------------|
| **Model** | Data + rules | `Subscription`, DTOs (`CreateSubscriptionRequest`), `AppDbContext` |
| **View** | HTML UI | *None* — you return **JSON**, not Razor pages |
| **Controller** | Handles HTTP, calls model | `SubscriptionsController`, `HealthController` |

`AddControllers()` registers the **Controller** part: classes with `[Route]` / `[HttpGet]` that return `ActionResult` / `IActionResult`.

So people still say “MVC API” meaning **controller-based endpoints**, even without views.

---

## OpenAPI document — what it is

**OpenAPI** is a **standard JSON/YAML description** of your HTTP API:

- Paths (`/api/subscriptions`)
- Methods (GET, POST)
- Request/response shapes (schemas)
- Status codes

In Development, `AddOpenApi()` + `MapOpenApi()` exposes it at **`/openapi/v1.json`**.

That file is **not** your app logic — it is **metadata** for:

- Swagger UI / Scalar (human-friendly docs)
- Code generators (client SDKs)
- API gateways, tests

You do **not** yet have a browser UI; only the raw document.

---

## DI — Dependency Injection

**Problem:** `SubscriptionsController` needs `AppDbContext`. You could `new AppDbContext(...)` inside the controller, but then:

- Hard to test (real database every time)
- Connection settings duplicated
- Lifetime bugs (who disposes the context?)

**DI container** (built in `CreateBuilder` / `Build()`):

1. **Registration** (startup): `AddDbContext<AppDbContext>(...)`, `AddControllers()`.
2. **Resolution** (per request): controller is created; container injects `AppDbContext`.

**Terms:**

| Term | Meaning |
|------|---------|
| **Service** | Something registered in DI (e.g. `AppDbContext`) |
| **Lifetime** | How long one instance lives — DbContext is typically **scoped** (one per HTTP request) |
| **Constructor injection** | `SubscriptionsController(AppDbContext db)` — framework passes `db` |

`CreateScope()` in `Migrate()` block creates a **manual scope** for startup work outside a request.

---

## Middleware pipeline

Middleware = components that wrap each request in order. Registered with `app.Use...()` and `Map...()`.

**Your order:**

1. (Dev) OpenAPI endpoint
2. `UseHttpsRedirection`
3. `UseAuthorization`
4. `MapControllers` → endpoint middleware

Each can:

- Do work **before** calling `next`
- Call **next** middleware
- Do work **after** on the way out
- **Short-circuit** (return response without calling next — e.g. auth failure)

---

## Authorization without authentication (current gap)

- **`UseAuthentication()`** — *who are you?* (cookie, JWT, …) — **not called / not configured**
- **`UseAuthorization()`** — *are you allowed?* — registered, but with no identity and no `[Authorize]`, **everyone passes**

See [`deferred-after-current-arcs.md`](../architecture/deferred-after-current-arcs.md).

When you add JWT, typical order:

`UseAuthentication()` → `UseAuthorization()`

---

## Per-request flow (terminology)

| Step | Term | What happens |
|------|------|----------------|
| 1 | **Kestrel** | Web server reads HTTP |
| 2 | **Middleware** | HTTPS redirect, etc. |
| 3 | **Routing** | Match URL + verb to endpoint |
| 4 | **Model binding** | JSON → `CreateSubscriptionRequest` |
| 5 | **Model validation** | Data annotations → 400 if invalid |
| 6 | **Action execution** | Your controller method runs |
| 7 | **Result execution** | `Ok()`, `CreatedAtAction()` → JSON response |
| 8 | **EF Core** | `SaveChangesAsync` → SQL to SQLite |

---

## Related files

| File | Role |
|------|------|
| `Program.cs` | Host, DI registration, middleware, migrate on startup |
| `appsettings.json` | Connection string, logging |
| `launchSettings.json` | Dev URLs, `ASPNETCORE_ENVIRONMENT` |
| `Data/AppDbContext.cs` | EF session to database |
| `Controllers/*.cs` | HTTP endpoints |

---

## `public partial class Program`

Top-level statements compile to a hidden `Program` class. `partial class Program` exposes that type for **WebApplicationFactory** in tests.