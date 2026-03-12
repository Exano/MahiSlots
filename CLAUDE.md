# MahiSlots - Claude Development Guide

## Architecture Overview
Premium browser-based slot machine platform (demo credits, not real money).
Server-authoritative: the server decides all outcomes, the client only animates results.

**Stack**: C# / ASP.NET Core (.NET 9) backend, React + TypeScript + Babylon.js frontend, PostgreSQL

**Clean Architecture dependency rule**: Api → Application → Core ← Infrastructure (inward only)

## Project Structure
```
src/
  MahiSlots.Core/           # Domain: entities, value objects, enums, interfaces, game math (ZERO external deps)
  MahiSlots.Application/    # Use cases: MediatR commands/queries (depends only on Core)
  MahiSlots.Infrastructure/ # EF Core, repos, external services (depends on Core + Application)
  MahiSlots.Api/            # Controllers, middleware, DI wiring (depends on Application + Infrastructure)
  client/                   # React + TypeScript + Babylon.js (presentation only)
tests/
  MahiSlots.Core.Tests/
  MahiSlots.Application.Tests/
  MahiSlots.Api.Tests/
  MahiSlots.E2E/
```

## Coding Conventions
- **Sealed classes** by default for all non-abstract types
- **Record types** for DTOs and value objects
- **Nullable reference types** enabled across all projects (`<Nullable>enable</Nullable>`)
- **Async suffix** on all async methods (e.g., `GetUserAsync`)
- **CancellationToken** passed through all async call chains
- All public methods must accept `CancellationToken ct` as final parameter
- Use `snake_case` for PostgreSQL column/table names (EF fluent API)
- Use `PascalCase` for C# members
- No `#region` blocks
- No `this.` prefix unless disambiguation required

## Domain Invariants (Non-Negotiable)
1. Wallet balance may NEVER go below zero
2. Every balance-affecting event creates exactly one append-only ledger entry
3. Wallet snapshot must be explainable by ledger history
4. Completed spins are immutable (corrections via new events only)
5. Duplicate idempotency keys must not create duplicate financial effects
6. Spin cannot be marked resolved unless financial side effects are persisted
7. Admin adjustments are ledger-backed with operator identity and reason
8. Each spin records the game_config_version used to resolve it
9. Client NEVER resolves outcomes or mutates credits

## TDD Protocol
1. Write failing test first (Red)
2. Write minimum code to pass (Green)
3. Refactor with tests passing (Refactor)
- Domain entities: test invariants and state transitions
- Application handlers: test with mocked repositories
- API: integration tests with Testcontainers + WebApplicationFactory

## Dev Commands
```bash
# Backend
dotnet build                                    # Build solution
dotnet test                                     # Run all backend tests
dotnet test tests/MahiSlots.Core.Tests/         # Core unit tests only
dotnet test tests/MahiSlots.Application.Tests/  # Application tests only
dotnet test tests/MahiSlots.Api.Tests/          # Integration tests

# Database
docker compose up -d                            # Start PostgreSQL
dotnet ef database update --project src/MahiSlots.Infrastructure/ --startup-project src/MahiSlots.Api/

# Frontend
cd src/client && npm install && npm run dev     # Start dev server
cd src/client && npm test                       # Run frontend tests

# API
dotnet run --project src/MahiSlots.Api/         # Start API (Swagger at /swagger)
```

## Git Conventions
- Conventional commits: `feat:`, `fix:`, `test:`, `chore:`, `refactor:`, `docs:`
- Feature branches: `feature/<short-description>`
- One logical change per commit
