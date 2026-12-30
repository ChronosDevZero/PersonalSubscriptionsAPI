# Subscriptions data & API

**Last updated:** 2026-12-30

## Storage

- **SQLite** file `subscriptions.db` (gitignored), connection `ConnectionStrings:Default`.
- **EF Core 10** — `AppDbContext`, migrations in `Data/Migrations/`.
- Development: `Database.Migrate()` on startup.

## Model

`Subscription`: `Id`, `UserId` (FK → `AppUser`), `Name`, `Amount`, `Currency`, `BillingCycle`, `NextRenewalDate`, `Category`, `IsActive`, `Notes`, `CreatedAt`.

`UserId` is set server-side on create from the JWT; never accepted from client DTOs.

## HTTP

`SubscriptionsController` — `[Authorize]` on all actions.

- `GET/POST /api/subscriptions`, `GET/PUT/DELETE /api/subscriptions/{id}`
- Queries filtered by authenticated user id; another user’s id returns **404**.

Public: `GET /health`, `POST /api/auth/register`, `POST /api/auth/login`.

## Tests

`CustomWebApplicationFactory` + `AuthTestHelper`; integration tests use bearer tokens. Cross-user access expects **404**.

## Gaps / next arcs

README auth examples; OpenAPI UI polish — see arc 3 task 3 and [`deferred-after-current-arcs.md`](deferred-after-current-arcs.md).