# ORION Ops Platform

[![CI](https://github.com/JheyssonD/orion-ops-platform/actions/workflows/ci.yml/badge.svg)](https://github.com/JheyssonD/orion-ops-platform/actions/workflows/ci.yml)

**ORION** is a Manufacturing Execution System (MES) focused on plant operations: production orders, catalogs (products, machines, work centers), routing, downtime, and OEE-oriented dashboards. It models shop-floor reality as **deterministic, idempotent, auditable events** rather than loosely synced mutable state.

This repository is a full-stack portfolio project that reflects industrial systems experience: multitenancy by plant, domain aggregates, outbox-based consistency, and an Angular operations UI.

## Stack

| Layer | Technology |
| --- | --- |
| API | .NET 10, ASP.NET Core, MediatR, EF Core, Serilog, SignalR, JWT |
| Domain | Aggregates, Result types, plant-scoped tenancy |
| Persistence | SQL Server LocalDB, Outbox processor, migrations |
| UI | Angular 22, Tailwind CSS, Vitest, Playwright (e2e local) |

## Architecture (Phase 1 — Low-Cost)

- **Modular monolith** with **Vertical Slice Architecture** (feature folders: endpoint → handler → aggregate → EF → outbox).
- **Logical CQRS**: commands mutate aggregates; queries stay read-oriented on the same database.
- **Strict multitenancy** by `PlantId` / tenant claims on commands, queries, and events.
- **Outbox pattern** for transactional consistency between state changes and downstream side effects.
- Full engineering constitution: [docs/dme/README.md](docs/dme/README.md).

## Modules

- **Auth & users** — login/register, roles (SystemAdmin, PlantAdmin, Operator, Viewer)
- **Plants** — plant administration and feature flags
- **Catalogs** — products, machines, work centers, operations
- **Routing** — process / routing definitions
- **Production** — orders lifecycle, operation start/complete, bulk release/cancel
- **Downtime** — start/end downtime events
- **Dashboards** — orders overview and OEE-oriented views (SignalR hub available)

## Prerequisites

- .NET 10 SDK
- Node.js 24.15+ (or 22.22.3+) and npm
- SQL Server LocalDB (or adjust the connection string)

## Quick start

### 1. API

```powershell
cd services/Orion.Api
copy appsettings.Development.json.example appsettings.Development.json
# Edit Jwt:SecretKey to a local secret (32+ characters)
dotnet restore ..\Orion.slnx
dotnet run --project .\Orion.Api.csproj --launch-profile http
```

- Swagger: `http://localhost:5104/swagger`
- Health: `http://localhost:5104/health`
- On startup the API seeds roles, a default plant (`plant-alpha`), and demo users.

### 2. UI

```powershell
cd ui/orion-ui
npm ci
npm start
```

- App: `http://localhost:4225` (proxied to the API via `proxy.conf.json`)

### Tests

```powershell
# Backend
dotnet test services/Orion.Tests/Orion.Tests.csproj

# Frontend unit tests
cd ui/orion-ui
npm test

# E2E (optional, local Playwright)
npx playwright test
```

## Demo users (seed)

Password for all seeded accounts: `password123`

| Email | Role |
| --- | --- |
| `admin@orion.com` | SystemAdmin |
| `plantadmin@orion.com` | PlantAdmin |
| `operator@orion.com` | Operator |
| `viewer@orion.com` | Viewer |

## Repository layout

```text
services/          .NET solution (Api, Domain, Infrastructure, Tests)
ui/orion-ui/       Angular 22 frontend
docs/dme/          Documento Maestro de Ingeniería (constitution)
.github/workflows/ CI (dotnet test + Angular build)
```

## Security notes

- `Jwt:SecretKey` is **not** committed. Use `appsettings.Development.json` (gitignored) or the `Jwt__SecretKey` environment variable.
- Seed passwords are for local demo only; change them before any shared or production deployment.

## License

MIT — see [LICENSE](LICENSE).
