# MahiSlots.Core - Domain Layer

## Rules
- ZERO external NuGet dependencies (no MediatR, no EF Core, no System.Text.Json attributes)
- Pure domain logic: entities, value objects, enums, interfaces, game math
- All entities are sealed classes with private setters
- Use factory methods instead of public constructors
- Domain exceptions for invariant violations
- Repository interfaces defined here, implemented in Infrastructure

## Key Types
- **Entities**: User, Wallet, Session, ExternalIdentity, WalletLedgerEntry, Spin, GameConfigVersion
- **Value Objects**: IdempotencyKey (record)
- **Enums**: SpinStatus, LedgerEventType, UserRole, SymbolType
- **Game Math**: PaylineDefinitions, ReelResolver, PaylineEvaluator, ScatterEvaluator, OutcomeResolver, GameConfig

## Invariants to Enforce in Code
- Wallet.Balance >= 0 always
- WalletLedgerEntry.Amount != 0
- Spin state machine: PENDING → WAGER_POSTED → RESOLVED_WIN/RESOLVED_LOSS (+ FAILED → REFUNDED)
- TopOff only when balance < 200, with 15-min cooldown
