# Arc: Subscriptions data & CRUD

**Status:** Completed
**Created:** 2026-12-28
**Completed:** 2026-12-30

---

## Goal

Persist **subscriptions** with EF Core + SQLite and expose **REST CRUD** with validation and tests. No auth yet (single-user local DB); JWT in a later arc.

---

## Tasks

| # | Task | Status | Link |
|---|------|--------|------|
| 1 | EF Core, SQLite, Subscription model, migration | Completed | [ef-core-subscription-model.md](../tasks/completed/subscriptions-data-crud/ef-core-subscription-model.md) |
| 2 | Subscriptions CRUD API + validation | Completed | [subscriptions-crud-api.md](../tasks/completed/subscriptions-data-crud/subscriptions-crud-api.md) |
| 3 | Integration tests for subscriptions | Completed | [subscriptions-integration-tests.md](../tasks/completed/subscriptions-data-crud/subscriptions-integration-tests.md) |

---

## Architecture / Docs References

- [`../architecture/subscriptions-data.md`](../architecture/subscriptions-data.md)
- [`../architecture/coding-practices.md`](../architecture/coding-practices.md)

---

## Notes

Arc signed off 2026-12-30. **Next arc candidate:** JWT auth + user-scoped subscriptions.