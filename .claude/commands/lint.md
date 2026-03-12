Check formatting for backend and frontend:

1. Backend: `dotnet format MahiSlots.sln --verify-no-changes --verbosity diagnostic`
2. Frontend (if exists): `cd src/client && npx eslint src/ --ext .ts,.tsx`
