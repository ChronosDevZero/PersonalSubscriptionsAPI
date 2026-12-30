# Personal Subscriptions API

A small **ASP.NET Core Web API** for tracking recurring subscriptions (name, price, billing cycle, renewal date). Built as a **portfolio piece**: layered design, **EF Core migrations**, **JWT authentication**, and **integration tests**.

Each user registers, receives a **Bearer token**, and manages **only their own** subscription rows.

---

## What it demonstrates

| Topic | In this repo |
|-------|----------------|
| REST CRUD | `GET/POST/PUT/DELETE` on `/api/subscriptions` |
| Validation | Data annotations on request DTOs → `400` |
| Persistence | SQLite + EF Core `AppDbContext` + migrations |
| Auth | Register/login, JWT bearer, `[Authorize]` on subscriptions |
| Multi-tenant (per user) | `Subscription.UserId` + scoped queries |
| Testing | xUnit + `WebApplicationFactory` (health, CRUD, auth, isolation) |

---

## Stack

- **.NET 10** — ASP.NET Core Web API (controllers)
- **EF Core 10** + **SQLite** (`subscriptions.db`, gitignored)
- **JWT Bearer** authentication (`Microsoft.AspNetCore.Authentication.JwtBearer`)
- **OpenAPI** — JSON document in Development (`AddOpenApi` / `MapOpenApi`)
- **Tests** — `PersonalSubscriptionsAPI.Tests` (xUnit)

---

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) **10.x** (match `TargetFramework` in the `.csproj`)

---

## Quick start

**Git / GitHub Desktop:** add this folder as the repo root  
(`projects/PersonalSubscriptionsAPI/PersonalSubscriptionsAPI/`).

```powershell
dotnet restore PersonalSubscriptionsAPI.slnx
dotnet run --project PersonalSubscriptionsAPI.csproj
```

| Profile | URL |
|---------|-----|
| HTTP | `http://localhost:5150` |
| HTTPS (Visual Studio) | `https://localhost:7237` |

In **Development**, EF runs pending **migrations** on startup and creates `subscriptions.db` if needed.

### 1. Check the API is up

```http
GET http://localhost:5150/health
```

### 2. Register (or login)

```http
POST http://localhost:5150/api/auth/register
Content-Type: application/json

{
  "email": "you@example.com",
  "password": "Password1!"
}
```

Response (camelCase JSON):

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "expiresAt": "2026-12-30T20:00:00+00:00"
}
```

Use **`POST /api/auth/login`** with the same email/password to get a new token later.

### 3. Call subscriptions with the token

```http
GET http://localhost:5150/api/subscriptions
Authorization: Bearer <paste accessToken here>
```

**Visual Studio:** open `PersonalSubscriptionsAPI.http` — run **register** first; later requests use `{{registerUser.response.body.$.accessToken}}`.

**PowerShell:**

```powershell
$register = @{
  email    = "you@example.com"
  password = "Password1!"
} | ConvertTo-Json

$auth = Invoke-RestMethod `
  -Method Post `
  -Uri "http://localhost:5150/api/auth/register" `
  -Body $register `
  -ContentType "application/json"

$headers = @{ Authorization = "Bearer $($auth.accessToken)" }
Invoke-RestMethod -Uri "http://localhost:5150/api/subscriptions" -Headers $headers
```

### Create a subscription (example body)

```http
POST http://localhost:5150/api/subscriptions
Authorization: Bearer <accessToken>
Content-Type: application/json

{
  "name": "Spotify",
  "amount": 9.99,
  "currency": "EUR",
  "billingCycle": 1,
  "nextRenewalDate": "2026-01-15",
  "category": "Streaming",
  "isActive": true
}
```

`billingCycle`: `0` = Weekly, `1` = Monthly, `2` = Yearly.

---

## Configuration

### Connection string

`appsettings.json`:

```json
"ConnectionStrings": { "Default": "Data Source=subscriptions.db" }
```

### JWT

| Setting | Purpose |
|---------|---------|
| `Jwt:Issuer` / `Jwt:Audience` | Must match between token creation and validation |
| `Jwt:SigningKey` | **Secret** — min 32 characters (`[MinLength(32)]`) |
| `Jwt:ExpirationMinutes` | Access token lifetime (default 60) |

**Development:** `appsettings.Development.json` includes a **local-only** signing key so F5 works out of the box. Treat it as public (it is in git); do **not** reuse in production.

**Override locally (recommended before deploy):**

```powershell
dotnet user-secrets init --project PersonalSubscriptionsAPI.csproj
dotnet user-secrets set "Jwt:SigningKey" "replace-with-long-random-secret-32-chars-min" --project PersonalSubscriptionsAPI.csproj
```

**Production / staging:** set `Jwt:SigningKey` via environment variables or your host’s secret store — never commit real keys.

---

## HTTP API reference

| Method | Path | Auth | Description |
|--------|------|------|-------------|
| `GET` | `/health` | — | Liveness (`{ "status": "healthy" }`) |
| `GET` | `/api` | — | Assembly name and version |
| `POST` | `/api/auth/register` | — | Create user; returns JWT (`409` if email taken) |
| `POST` | `/api/auth/login` | — | Returns JWT (`401` if invalid) |
| `GET` | `/api/subscriptions` | Bearer | List current user's subscriptions |
| `POST` | `/api/subscriptions` | Bearer | Create (`201` + body) |
| `GET` | `/api/subscriptions/{id}` | Bearer | Get one (`404` if missing or not yours) |
| `PUT` | `/api/subscriptions/{id}` | Bearer | Full update |
| `DELETE` | `/api/subscriptions/{id}` | Bearer | Delete (`204`) |

**Development only:** OpenAPI JSON at `/openapi/v1.json` (no Swagger UI in this repo).

---

## Solution layout

```text
PersonalSubscriptionsAPI.slnx
PersonalSubscriptionsAPI.csproj      # Web API
Program.cs                           # DI, JWT, EF, pipeline
Controllers/                         # Health, ApiInfo, Auth, Subscriptions
Contracts/                           # HTTP request/response DTOs
Models/                              # EF entities
Data/                                # AppDbContext + Migrations/
Services/                            # JWT token issuance
PersonalSubscriptionsAPI.Tests/      # Integration tests
PersonalSubscriptionsAPI.http        # VS HTTP client examples
cursor/                              # Arc/task workflow docs (optional read)
```

---

## Tests

```powershell
dotnet test PersonalSubscriptionsAPI.slnx
```

Covers health, subscription CRUD + validation, unauthorized access, and cross-user isolation (5 tests).

---

## Database migrations

After changing `Models/` or `AppDbContext`:

```powershell
dotnet ef migrations add YourMigrationName --output-dir Data/Migrations
```

Apply locally: restart the API in Development (`Database.Migrate()`), or:

```powershell
dotnet ef database update
```

Requires [EF Core tools](https://learn.microsoft.com/ef/core/cli/dotnet): `dotnet tool install --global dotnet-ef`

---

## Repo layout (portfolio hub)

- **This folder** — git root (solution, source, tests, README).
- **Parent** `../` — optional hub wrapper; not used for Git.

**Roadmap slug:** `personal-finance-subscriptions-api` (see portfolio hub `cursor/projects/finished/`).