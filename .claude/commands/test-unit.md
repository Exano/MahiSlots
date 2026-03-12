Run Core + Application unit tests only (no database required):

```bash
dotnet test tests/MahiSlots.Core.Tests/ --verbosity normal && dotnet test tests/MahiSlots.Application.Tests/ --verbosity normal
```
