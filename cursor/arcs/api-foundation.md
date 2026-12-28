# Arc: API foundation

**Status:** Completed
**Created:** 2026-12-28
**Completed:** 2026-12-28

---

## Goal

Replace the Visual Studio template with a **real API shell** ready for subscriptions: no weather sample, health/metadata endpoints, tests, README, and a GitHub-friendly outer repo layout. After this arc, the repo builds, tests pass, and docs explain how to run it.

---

## Tasks

| # | Task | Status | Link |
|---|------|--------|------|
| 1 | Remove template sample; add health API | Completed | [remove-template-add-health.md](../tasks/completed/api-foundation/remove-template-add-health.md) |
| 2 | Add xUnit project and smoke tests | Completed | [add-test-project-smoke-tests.md](../tasks/completed/api-foundation/add-test-project-smoke-tests.md) |
| 3 | README and outer git root hygiene | Completed | [readme-outer-git-root.md](../tasks/completed/api-foundation/readme-outer-git-root.md) |

---

## Architecture / Docs References

- [`../architecture/coding-practices.md`](../architecture/coding-practices.md)
- [`../project-structure.md`](../project-structure.md)

---

## Arc review (2026-12-28)

**Shipped:** `GET /health`, `GET /api` (with metadata error handling), xUnit + `WebApplicationFactory` smoke test, outer README + single git root + `.gitignore` cleanup (removed duplicate inner git/gitignore).

**Follow-ups (later arcs, not blockers):** first GitHub commit when ready; optional Scalar/Swagger UI; full ASP.NET health checks pipeline.

**Next arc (candidate):** EF Core + SQLite, subscription entity, migrations, CRUD API.