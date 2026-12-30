# Subscriptions data & API

**Last updated:** 2026-12-28

## Storage

- **SQLite** file `subscriptions.db` (gitignored), connection `ConnectionStrings:Default`.
- **EF Core 10** — `AppDbContext`, migrations in `Data/Migrations/`.
- Development: `Database.Migrate()` on startup.

## Model

`Subscription`: `Id`, `Name`, `Amount`, `Currency`, `BillingCycle`, `NextRenewalDate`, `Category`, `IsActive`, `Notes`, `CreatedAt`.

## HTTP

`SubscriptionsController` — `GET/POST /api/subscriptions`, `GET/PUT/DELETE /api/subscriptions/{id}`.

## Tests

`CustomWebApplicationFactory` overrides SQLite to a temp file per factory; integration tests cover CRUD + validation 400.

## Gaps / next arcs

See [`deferred-after-current-arcs.md`](deferred-after-current-arcs.md) (e.g. `UseAuthorization()` without auth yet).