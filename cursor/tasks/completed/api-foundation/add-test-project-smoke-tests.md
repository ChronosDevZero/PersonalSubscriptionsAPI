# Task: Add xUnit project and smoke tests

**Arc:** [API foundation](../../arcs/api-foundation.md)
**Status:** Completed
**Priority:** Normal
**Created:** 2026-12-28
**Completed:** 2026-12-28

---

## Description

Add a **test project** to the solution and prove the API starts with an integration smoke test against the health endpoint.

---

## Steps

- [x] Add **xUnit Test Project** to the solution (`PersonalSubscriptionsAPI.Tests`) with reference to the Web API project
- [x] Add `Microsoft.AspNetCore.Mvc.Testing` package; use `WebApplicationFactory` to host the API in tests
- [x] Write `GetHealth_ReturnsOk_WithHealthyStatus` calling `/health` and asserting 200
- [x] `dotnet test` passes from the inner solution folder
- [x] Note test command in project `progress.md` when done

---

## Notes

- `public partial class Program` in `Program.cs` for test host.
- Web SDK globs nested test sources — excluded `PersonalSubscriptionsAPI.Tests/**` from the web `.csproj`.