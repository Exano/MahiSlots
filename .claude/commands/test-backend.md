Run all .NET backend tests (unit + integration, no E2E):

```bash
dotnet test MahiSlots.sln --verbosity normal --filter "FullyQualifiedName!~E2E"
```

Note: Integration tests require Docker for Testcontainers PostgreSQL.
