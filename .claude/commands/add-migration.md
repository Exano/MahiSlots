Create a new EF Core migration. Pass the migration name as argument: $ARGUMENTS

```bash
dotnet ef migrations add $ARGUMENTS --project src/MahiSlots.Infrastructure/ --startup-project src/MahiSlots.Api/ --output-dir Persistence/Migrations
```
