Run the full test suite (backend + frontend):

1. Run `dotnet test MahiSlots.sln --verbosity normal` from the repo root
2. If frontend exists at src/client, run `cd src/client && npm test -- --watchAll=false`
3. Report any failures clearly
