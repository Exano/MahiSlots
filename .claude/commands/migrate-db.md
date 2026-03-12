Apply all pending EF Core migrations to the local development database:

```bash
dotnet ef database update --project src/MahiSlots.Infrastructure/ --startup-project src/MahiSlots.Api/
```

Requires: Docker PostgreSQL running (`docker compose up -d`)
