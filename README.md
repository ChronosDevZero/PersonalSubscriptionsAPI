# Personal Subscriptions API

Junior portfolio API for tracking personal subscriptions (finance). Roadmap: CRUD, EF Core, JWT, and Swagger in later arcs.

## Stack

- ASP.NET Core Web API (.NET 10)
- Controllers, OpenAPI in Development
- xUnit + `WebApplicationFactory` integration tests

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) 10.x (or matching the solution `TargetFramework`)

## Run

From this folder (git repo root — add **this** folder in GitHub Desktop):

```powershell
dotnet run --project PersonalSubscriptionsAPI.csproj
```

HTTPS profile (Visual Studio): `https://localhost:7237`  
HTTP: `http://localhost:5150`

### Try it

```http
GET http://localhost:5150/health
GET http://localhost:5150/api
```

## Test

```powershell
dotnet test PersonalSubscriptionsAPI.slnx
```

## Subscriptions API

- `GET/POST /api/subscriptions`
- `GET/PUT/DELETE /api/subscriptions/{id}`

SQLite database `subscriptions.db` is created on first run in Development (see `appsettings.json`).

## Repo layout

- **This folder** — Visual Studio solution, source, tests, `cursor/` workflow, and **git root**.
- **Parent folder** (`../`) — optional hub wrapper only; not used for Git.