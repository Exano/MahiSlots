import type { SpinResultDto } from '../types/api';

// --- App-level phases ---

export type AppPhase =
  | 'Unauthenticated'
  | 'Authenticating'
  | 'Ready'
  | 'SpinRequested'
  | 'AnimatingResult'
  | 'FreeSpinSequence';

export interface GameState {
  phase: AppPhase;
  userId: string | null;
  displayName: string | null;
  role: string | null;
  walletBalance: number;
  canTopOff: boolean;
  wagerAmount: number;
  lastSpinResult: SpinResultDto | null;
  jackpotValue: number;
  freeSpinsRemaining: number;
  reelsStopped: boolean;
  error: string | null;
}

export const initialGameState: GameState = {
  phase: 'Unauthenticated',
  userId: null,
  displayName: null,
  role: null,
  walletBalance: 0,
  canTopOff: false,
  wagerAmount: 100,
  lastSpinResult: null,
  jackpotValue: 1_000_000,
  freeSpinsRemaining: 0,
  reelsStopped: false,
  error: null,
};

// --- Actions ---

export type GameAction =
  | { type: 'AUTH_START' }
  | { type: 'AUTH_SUCCESS'; userId: string; displayName: string; role: string; walletBalance: number; canTopOff: boolean }
  | { type: 'AUTH_FAIL'; error: string }
  | { type: 'LOGOUT' }
  | { type: 'SET_WAGER'; amount: number }
  | { type: 'SPIN_REQUESTED' }
  | { type: 'SPIN_RESULT'; result: SpinResultDto }
  | { type: 'REELS_STOPPED' }
  | { type: 'ANIMATION_COMPLETE' }
  | { type: 'FREE_SPIN_START' }
  | { type: 'TOP_OFF_SUCCESS'; newBalance: number }
  | { type: 'JACKPOT_UPDATE'; value: number }
  | { type: 'SET_ERROR'; error: string }
  | { type: 'CLEAR_ERROR' };

export function gameReducer(state: GameState, action: GameAction): GameState {
  switch (action.type) {
    case 'AUTH_START':
      return { ...state, phase: 'Authenticating', error: null };

    case 'AUTH_SUCCESS':
      return {
        ...state,
        phase: 'Ready',
        userId: action.userId,
        displayName: action.displayName,
        role: action.role,
        walletBalance: action.walletBalance,
        canTopOff: action.canTopOff,
        error: null,
      };

    case 'AUTH_FAIL':
      return { ...state, phase: 'Unauthenticated', error: action.error };

    case 'LOGOUT':
      return { ...initialGameState };

    case 'SET_WAGER':
      return { ...state, wagerAmount: action.amount };

    case 'SPIN_REQUESTED':
      return { ...state, phase: 'SpinRequested', error: null };

    case 'SPIN_RESULT': {
      const { result } = action;
      return {
        ...state,
        phase: 'AnimatingResult',
        lastSpinResult: result,
        walletBalance: result.walletBalance,
        jackpotValue: result.jackpotSnapshot > 0 ? result.jackpotSnapshot : state.jackpotValue,
        freeSpinsRemaining: result.remainingFreeSpins,
        canTopOff: result.walletBalance < 200,
        reelsStopped: false,
      };
    }

    case 'REELS_STOPPED':
      return { ...state, reelsStopped: true };

    case 'ANIMATION_COMPLETE':
      return {
        ...state,
        phase: state.freeSpinsRemaining > 0 ? 'FreeSpinSequence' : 'Ready',
      };

    case 'FREE_SPIN_START':
      return { ...state, phase: 'SpinRequested' };

    case 'TOP_OFF_SUCCESS':
      return {
        ...state,
        walletBalance: action.newBalance,
        canTopOff: action.newBalance < 200,
      };

    case 'JACKPOT_UPDATE':
      return { ...state, jackpotValue: action.value };

    case 'SET_ERROR':
      return { ...state, phase: 'Ready', error: action.error };

    case 'CLEAR_ERROR':
      return { ...state, error: null };

    default:
      return state;
  }
}
