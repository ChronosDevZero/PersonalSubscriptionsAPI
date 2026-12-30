# Task: `[Authorize]` and scoped subscription CRUD

**Arc:** [JWT auth & user-scoped subscriptions](../../arcs/jwt-auth-and-scoped-subscriptions.md)
**Status:** Completed
**Priority:** Normal
**Created:** 2026-12-30
**Completed:** 2026-12-30

---

## Description

Add `UserId` to `Subscription`, migration (existing rows: delete, seed policy, or one-off default — document choice), `[Authorize]` on subscriptions API, and filter create/read/update/delete by authenticated user id from JWT claims.

---

## Steps

- [x] `Subscription.UserId` + relationship in `OnModelCreating` + migration
- [x] `[Authorize]` on `SubscriptionsController` (class or per action)
- [x] On create: set `UserId` from `User` claims (never from client body)
- [x] On list/get/update/delete: constrain queries to current `UserId`; 404 when id exists but belongs to another user
- [x] Update `architecture/subscriptions-data.md` for user scoping

---

## Relevant Links

- [`../../architecture/authentication.md`](../../architecture/authentication.md)
- [`../../architecture/subscriptions-data.md`](../../architecture/subscriptions-data.md)

---

## Notes

- Migration `AddSubscriptionUserId` clears pre-auth `Subscriptions` rows (`DELETE`) before adding `UserId` FK.
- `Program.cs` JWT validation uses `IOptions<JwtOptions>` so test config overrides apply.
- Integration tests updated early (see task 3 for README).

---

## Blockers

_None_