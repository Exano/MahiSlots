# MahiSlots.Application - Use Cases

## Rules
- Depends only on MahiSlots.Core
- Uses MediatR for CQRS (IRequest/IRequestHandler)
- Commands mutate state, Queries read state
- All handlers are sealed classes
- DTOs are records in a nested Results/Requests namespace
- Inject repository interfaces from Core, never concrete implementations
- Always pass CancellationToken through

## Key Handlers
- ExchangeGoogleAuthCommand - auth code exchange → user + session
- GetCurrentUserQuery - profile + wallet snapshot
- TopOffWalletCommand - threshold/cooldown/idempotency → ledger entry
- ExecuteSpinCommand - the critical spin workflow handler
- GetSpinHistoryQuery / GetWalletLedgerQuery - keyset pagination
