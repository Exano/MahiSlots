# MahiSlots.Api - Web API Layer

## Rules
- Depends on Application + Infrastructure
- Controllers are thin: validate request → send MediatR command/query → return result
- Use [ApiController] attribute on all controllers
- Return ActionResult<T> with proper HTTP status codes
- Middleware: SessionAuthentication, CorrelationId
- DI wiring: register all services, MediatR, EF Core
- No business logic in controllers

## Endpoints
- POST /api/auth/google/exchange
- GET /api/me
- POST /api/spins
- POST /api/wallet/top-off
- GET /api/spins/history
- GET /api/wallet/ledger
- GET /api/jackpot
- POST /api/admin/wallet-adjustments
