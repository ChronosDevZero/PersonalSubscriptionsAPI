# Personal Subscriptions API

Junior portfolio API for tracking personal subscriptions (finance). Ships **EF Core + SQLite**, **JWT auth**, and **per-user CRUD** with integration tests.

## Stack

- ASP.NET Core Web API (.NET 10)
- Controllers, JWT Bearer, OpenAPI in Development
- EF Core 10 + SQLite
- xUnit + `WebApplicationFactory` integration tests

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) 10.x (or matching the solution `TargetFramework`)

## Configuration (JWT signing key)

Non-Development environments require a signing key of **at least 32 characters**. Local Development uses `appsettings.Development.json` by default.

Override for your machine (recommended before publishing):

```powershell
dotnet user-secrets init --project PersonalSubscriptionsAPI.csproj
dotnet user-secrets set "Jwt:SigningKey" "your-long-random-secret-at-least-32-chars" --project PersonalSubscriptionsAPI.csproj
```

Optional overrides: `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpirationMinutes` (see `appsettings.json`).

## Run

From this folder (git repo root — add **this** folder in GitHub Desktop):

```powershell
dotnet run --project PersonalSubscriptionsAPI.csproj
```

HTTPS profile (Visual Studio): `https://localhost:7237`  
HTTP: `http://localhost:5150`

### Try it

Public:

```http
GET http://localhost:5150/health
GET http://localhost:5150/api
```

Register and copy `accessToken` from the JSON body:

```http
POST http://localhost:5150/api/auth/register
Content-Type: application/json

{
  "email": "you@example.com",
  "password": "Password1!"
}
```

Then call protected endpoints with the token:

```http
GET http://localhost:5150/api/subscriptions
Authorization: Bearer <accessToken>
```

Same flow in PowerShell:

```powershell
$body = @{ email = "you@example.com"; password = "Password1!" } | ConvertTo-Json
$auth = Invoke-RestMethod -Method Post -Uri "http://localhost:5150/api/auth/register" -Body $body -ContentType "application/json"
$headers = @{ Authorization = "Bearer $($auth.accessToken)" }
Invoke-RestMethod -Uri "http://localhost:5150/api/subscriptions" -Headers $headers
```

See **`PersonalSubscriptionsAPI.http`** in Visual Studio: run **register** first; subscription requests reference `{{registerUser.response.body.$.accessToken}}`.

OpenAPI document (Development): `GET http://localhost:5150/openapi/v1.json`

## Test

```powershell
dotnet test PersonalSubscriptionsAPI.slnx
```

## HTTP API

| Area | Endpoints | Auth |
|------|-----------|------|
| Health | `GET /health` | None |
| Metadata | `GET /api` | None |
| Auth | `POST /api/auth/register`, `POST /api/auth/login` | None |
| Subscriptions | `GET/POST /api/subscriptions`, `GET/PUT/DELETE /api/subscriptions/{id}` | **Bearer JWT** |

Each user only sees their own subscriptions. Another user’s id returns **404**.

SQLite database `subscriptions.db` is created and migrated on first run in Development (`ConnectionStrings:Default` in `appsettings.json`).

## Repo layout

- **This folder** — Visual Studio solution, source, tests, `cursor/` workflow, and **git root**.
- **Parent folder** (`../`) — optional hub wrapper only; not used for Git.