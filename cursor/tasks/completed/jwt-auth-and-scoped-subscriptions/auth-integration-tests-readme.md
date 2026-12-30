# Task: Auth integration tests + README

**Arc:** [JWT auth & user-scoped subscriptions](../../arcs/jwt-auth-and-scoped-subscriptions.md)
**Status:** Completed
**Priority:** Normal
**Created:** 2026-12-30
**Completed:** 2026-12-30

---

## Description

Update `CustomWebApplicationFactory` and subscription tests to use JWT; add tests for unauthorized access and cross-user isolation; document register/login and calling protected endpoints in README.

---

## Steps

- [x] Factory: in-memory `Jwt` config + helper `CreateAuthenticatedClientAsync()` (register/login or test-only token helper)
- [x] Fix/update existing `SubscriptionsEndpointTests` to send bearer token
- [x] New tests: `GET /api/subscriptions` without token → 401; user B cannot GET user A’s id
- [x] README: user secrets for signing key, auth endpoints, example `Authorization: Bearer` with `.http` or curl
- [x] `dotnet test PersonalSubscriptionsAPI.slnx` green

---

## Relevant Links

- [`../../architecture/authentication.md`](../../architecture/authentication.md)

---

## Notes

Test signing key lives in `CustomWebApplicationFactory` in-memory config only.

---

## Blockers

_None_