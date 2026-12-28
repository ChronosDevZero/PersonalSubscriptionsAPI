# Coding practices

**Last updated:** 2026-12-28

Project-wide rules for **PersonalSubscriptionsAPI**. Hub rule **`csharp-dotnet-dev.mdc`** applies when the portfolio workspace is open.

---

## When user direction conflicts with practices

Explain the trade-off briefly. If the user insists, follow their direction and note the exception in the task MD **Notes**.

---

## Language and style

- **Target:** `net10.0`, C# current with the SDK — match `metadata.md`.
- Nullable reference types **on**; fix nullability on touched code.
- `async`/`await` for I/O; `CancellationToken` on public async APIs where appropriate.
- Controllers or minimal endpoints — stay consistent within a feature area.

---

## Project structure and dependencies

- **Current:** single Web API project (`PersonalSubscriptionsAPI/` nested folder).
- **Planned:** EF Core + SQLite, JWT auth — add projects/layers only when a task needs them.
- Prefer ASP.NET Core, EF Core, and BCL over custom frameworks.

---

## Object setup and DI

- Register services in `Program.cs` (or extension methods as the app grows).
- Constructor injection; `IOptions<T>` for configuration sections.
- No service locator or static mutable app state.

---

## Minimal API (design discipline)

No extra helpers or abstractions until a call site needs them. Remove template/sample code when replacing with real features.

---

## Testing

- Add `PersonalSubscriptionsAPI.Tests` (xUnit) when the first arc includes tests.
- Run `dotnet test` from solution before completing behavior tasks.

---

## Security and secrets

- JWT keys and connection strings via user secrets / environment variables — not committed.
- Use **HTTPS** profile for local dev (`launchSettings.json`).