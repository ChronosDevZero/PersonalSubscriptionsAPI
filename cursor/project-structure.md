# Project structure

**Last updated:** 2026-12-28

## Git layout

```
PersonalSubscriptionsAPI/                    ← optional hub wrapper (parent)
  PersonalSubscriptionsAPI/                  ← git repo root (GitHub Desktop): .git, README, .gitignore
    cursor/
    PersonalSubscriptionsAPI.slnx
    PersonalSubscriptionsAPI.csproj
    PersonalSubscriptionsAPI.Tests/
    Program.cs
    Controllers/
    Properties/launchSettings.json
    appsettings.json
```

## Build & run

From **this folder** (git repo root):

```powershell
dotnet build PersonalSubscriptionsAPI.slnx
dotnet run --project PersonalSubscriptionsAPI.csproj
dotnet test PersonalSubscriptionsAPI.slnx
```

## Notes

- OpenAPI: `AddOpenApi()` / `/openapi/v1.json` in Development.