# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

All commands run from `PSEAPrototype/` unless noted.

- Build: `dotnet build`
- Run locally (needs a reachable SQL Server + a real `appsettings.json`, see below): `dotnet run` — serves on `http://localhost:5065` (`https://localhost:7126` for the https profile)
- Run via Docker (app + its own SQL Server container, from the repo root `PSEA-AI-Prototype/`): `docker compose up --build` — serves on `http://localhost:8080`, SQL Server exposed on `localhost:1433` (sa / see `docker-compose.yml` for the password)
- Add a migration: `dotnet ef migrations add <Name>`
- Apply migrations manually: `dotnet ef database update` (not usually needed — see startup behavior below)

There is no test project and no linter/formatter config in this repo currently.

## Architecture

Standard layered ASP.NET Core Web API: `Controllers/` → `Services/` (interface + implementation, injected) → `Data/AppDbContext.cs` (EF Core, SQL Server). Two independent feature areas:

- **Customers** (`CustomersController` / `ICustomerService`+`CustomerService` / `Models/Customer.cs`) — CRUD over the `Customers` table, with server-side validation (`FirstName`/`LastName`/`Email` required, `Email` format) and email-uniqueness enforcement.
- **CodeGeneration** (`CodeGenerationController` / `IClaudeService`+`ClaudeService` / `Models/CodeGenerationRequest.cs`) — thin passthrough to the Anthropic Messages API (`POST https://api.anthropic.com/v1/messages`), returning generated text.

Things that aren't obvious from any single file:

- **Migrations auto-apply on startup.** `Program.cs` calls `db.Database.Migrate()` in a retry loop (10 attempts, 3s apart) instead of failing fast. If the DB is unreachable or a migration can't apply, the app appears to hang for up to ~30s before crashing with the real exception — check the underlying `SqlException`, not just "it didn't start."
- **`ApiController`'s automatic validation short-circuit is disabled** (`ApiBehaviorOptions.SuppressModelStateInvalidFilter = true` in `Program.cs`). By default `[ApiController]` returns its own `ValidationProblemDetails` response before an action body ever runs; that's turned off here so controllers can format their own validation error bodies. If you add a new controller and expect custom validation-error formatting, remember `ModelState.IsValid` won't be checked for you automatically.
- **Customer creation returns a result object, not a thrown exception**, to distinguish "duplicate email" from other failures without exceptions-as-control-flow: `CustomerService.CreateAsync` returns `CustomerCreateResult` (`Success`/`Customer`/`ErrorMessage`), and the controller maps a failed result to `409 Conflict`. Email uniqueness is checked twice — a pre-check query in the service, and a unique index on `Customers.Email` at the DB layer as a race-condition backstop (caught as `DbUpdateException`).
- **Two different DB targets depending on how you run it**, and they are not the same database: local `dotnet run` uses `appsettings.json`'s `ConnectionStrings:DefaultConnection` (host SQL Server, Windows auth via `Trusted_Connection`), while `docker compose` overrides that connection string via the `app` service's `ConnectionStrings__DefaultConnection` env var (the `sqlserver` container, SQL auth). Data seeded/created in one is invisible in the other.
- **`appsettings.json` is gitignored** (it holds a live Claude API key) — `appsettings.example.json` is the checked-in template; copy it to `appsettings.json` locally and fill in real values.
- **This repo is a subdirectory of a larger monorepo** (`Internal_Efforts`) with two git remotes configured on `main` — `origin` (Azure DevOps) and `github` (GitHub mirror). Pushing only goes to whichever remote you name; there's no auto-mirroring, so a push intended to reach both needs to be done twice.
