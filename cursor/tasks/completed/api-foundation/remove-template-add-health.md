# Task: Remove template sample; add health API

**Arc:** [API foundation](../../arcs/api-foundation.md)
**Status:** Completed
**Priority:** High
**Created:** 2026-12-28
**Completed:** 2026-12-28

---

## Description

Delete the WeatherForecast template and expose a small **health** (and optional **API info**) endpoint so the service has a clear identity before subscriptions land.

---

## Steps

- [x] Delete `WeatherForecast.cs`, `Controllers/WeatherForecastController.cs`, and weather lines in `PersonalSubscriptionsAPI.http`
- [x] Add `Controllers/HealthController.cs` (or minimal `MapGet`) with `GET /health` returning 200 + simple JSON (e.g. `{ "status": "healthy" }`)
- [x] Optional: `GET /` or `GET /api` with app name + version from assembly — useful for README examples
- [x] Run the API locally; confirm health responds on http/https ports from `launchSettings.json`
- [x] Update `PersonalSubscriptionsAPI.http` with a health request example

---

## Notes

- Added `ApiInfoController` → `GET /api` with error handling via `Problem()` when metadata missing.
- Verified locally: `GET http://127.0.0.1:5150/health` → `{ "status": "healthy" }`.