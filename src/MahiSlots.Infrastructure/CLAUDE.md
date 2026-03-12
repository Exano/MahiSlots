# MahiSlots.Infrastructure - Data & External Services

## Rules
- Depends on Core + Application
- Implements repository interfaces from Core
- EF Core with Fluent API only (no data annotations on entities)
- PostgreSQL snake_case naming convention
- All entity configurations in separate IEntityTypeConfiguration<T> classes
- Use IUnitOfWork pattern for transaction management

## Key Types
- AppDbContext
- Entity configurations (UserConfiguration, WalletConfiguration, etc.)
- Repository implementations (UserRepository, WalletRepository, etc.)
- GoogleAuthService (implements IAuthService from Core)
- EF Core migrations
