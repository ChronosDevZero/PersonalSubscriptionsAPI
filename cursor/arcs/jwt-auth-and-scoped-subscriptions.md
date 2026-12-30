# Arc: JWT auth & user-scoped subscriptions

**Status:** Completed
**Created:** 2026-12-30
**Completed:** 2026-12-30

---

## Goal

Add **JWT bearer authentication** so `/api/subscriptions` is **protected** and each user only sees **their own** rows. Deliver register/login (or equivalent token issuance), config via **user secrets** for signing keys, migration for users + `UserId` on subscriptions, updated integration tests, and README auth examples. Optional polish: OpenAPI UI (Scalar/Swagger) in a follow-up task.

Aligns with hub roadmap: **JWT**, **Swagger** (UI optional here), **auth** on top of existing CRUD + migrations.

---

## Tasks

| # | Task | Status | Link |
|---|------|--------|------|
| 1 | JWT + users + register/login | Completed | [jwt-users-register-login.md](../tasks/completed/jwt-auth-and-scoped-subscriptions/jwt-users-register-login.md) |
| 2 | `[Authorize]` and scoped subscription CRUD | Completed | [scope-subscriptions-by-user.md](../tasks/completed/jwt-auth-and-scoped-subscriptions/scope-subscriptions-by-user.md) |
| 3 | Auth integration tests + README | Completed | [auth-integration-tests-readme.md](../tasks/completed/jwt-auth-and-scoped-subscriptions/auth-integration-tests-readme.md) |

---

## Architecture / Docs References

- [`../architecture/authentication.md`](../architecture/authentication.md)
- [`../architecture/subscriptions-data.md`](../architecture/subscriptions-data.md)
- [`../architecture/deferred-after-current-arcs.md`](../architecture/deferred-after-current-arcs.md)
- [Microsoft Learn — JWT Bearer auth](https://learn.microsoft.com/aspnet/core/security/authentication/)

---

## Notes

- **Approach:** Custom `AppUser` entity + password hashing (ASP.NET Core `PasswordHasher<T>`), **not** full Identity UI — keeps scope portfolio-sized.
- **Public endpoints:** `GET /health`; `POST /api/auth/register` and `POST /api/auth/login` (names may adjust in task 1).
- **Claims:** Use `sub` or `NameIdentifier` claim = user id for scoping queries.
- Arc signed off 2026-12-30. **Optional next:** OpenAPI UI (Scalar/Swagger) per roadmap “Swagger” wording.