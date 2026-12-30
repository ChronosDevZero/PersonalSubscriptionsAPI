# Task: JWT + users + register/login

**Arc:** [JWT auth & user-scoped subscriptions](../../arcs/jwt-auth-and-scoped-subscriptions.md)
**Status:** Completed
**Priority:** Normal
**Created:** 2026-12-30
**Completed:** 2026-12-30

---

## Description

Introduce `AppUser`, EF migration, JWT bearer authentication in `Program.cs`, and `AuthController` (or `api/auth`) with register + login returning a JWT. Store signing key via user secrets / config (document in README stub if full README task is later).

---

## Steps

- [x] Add `AppUser` model + `DbSet` + migration (`Data/Migrations/`)
- [x] Add `JwtOptions` (or similar) bound from configuration; document user-secrets key name
- [x] `AddAuthentication(JwtBearerDefaults.AuthenticationScheme)` + `AddJwtBearer` validation parameters
- [x] `UseAuthentication()` before `UseAuthorization()` in pipeline
- [x] Register: validate email/password, hash password, persist user, return token (or 409 if duplicate)
- [x] Login: verify password, return token; 401 on failure
- [x] Smoke: manual or `.http` examples for register/login (subscriptions still public until task 2 — note in PR/commit)

---

## Relevant Links

- [`../../architecture/authentication.md`](../../architecture/authentication.md)
- [Configure JWT Bearer](https://learn.microsoft.com/aspnet/core/security/authentication/configure-jwt-bearer-authentication)

---

## Notes

- Dev signing key in `appsettings.Development.json`; override with user secret `Jwt:SigningKey` for non-Development.
- Subscriptions still public until task 2.

---

## Blockers

_None_