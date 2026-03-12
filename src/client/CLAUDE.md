# MahiSlots Client - React + TypeScript + Babylon.js

## Rules
- Presentation-only layer: NEVER resolves outcomes, calculates payouts, or touches credit balances
- All game logic lives on the server — client sends requests and animates responses
- State management via React Context + useReducer (GameContext)
- API client uses fetch with credentials: 'include' for HTTP-only cookie auth
- Babylon.js is lazy-loaded for code splitting (dynamic import in SlotScene)

## Key Structure
- `api/` — Fetch wrapper, typed API client (client.ts, admin.ts)
- `types/` — TypeScript types mirroring backend request/response shapes
- `state/` — GameContext provider, gameReducer with AppPhase state machine
- `scene/` — Babylon.js 3D slot machine (lazy-loaded)
- `components/` — React components organized by domain (auth, game, wallet, admin, shared)

## App Phases
Unauthenticated → Authenticating → Ready → SpinRequested → AnimatingResult → FreeSpinSequence

## Testing
- Vitest + React Testing Library + jsdom
- Run: `npm test` or `npm run test:watch`
- MSW available for API mocking in component tests

## Dev
- `npm run dev` — starts Vite dev server on port 3000 with API proxy
- `npm run build` — production build with code splitting
