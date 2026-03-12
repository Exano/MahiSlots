# MahiSlots.Api.Tests - Integration Tests

## Rules
- Uses WebApplicationFactory + Testcontainers (PostgreSQL)
- Real database, real HTTP pipeline, mocked external services (Google Auth)
- TestAuthHandler for bypassing auth in tests
- Each test class gets a fresh database state
- Test the full HTTP request/response cycle
