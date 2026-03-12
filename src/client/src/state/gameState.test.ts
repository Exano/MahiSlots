import { describe, it, expect } from 'vitest';
import { gameReducer, initialGameState, type GameState } from './gameState';
import type { SpinResultDto } from '../types/api';

describe('gameReducer', () => {
  it('starts in Unauthenticated phase', () => {
    expect(initialGameState.phase).toBe('Unauthenticated');
  });

  it('AUTH_START transitions to Authenticating', () => {
    const state = gameReducer(initialGameState, { type: 'AUTH_START' });
    expect(state.phase).toBe('Authenticating');
    expect(state.error).toBeNull();
  });

  it('AUTH_SUCCESS transitions to Ready with user data', () => {
    const state = gameReducer(initialGameState, {
      type: 'AUTH_SUCCESS',
      userId: 'u1',
      displayName: 'Test User',
      role: 'Player',
      walletBalance: 1000,
      canTopOff: false,
    });

    expect(state.phase).toBe('Ready');
    expect(state.userId).toBe('u1');
    expect(state.displayName).toBe('Test User');
    expect(state.walletBalance).toBe(1000);
    expect(state.canTopOff).toBe(false);
  });

  it('AUTH_FAIL transitions back to Unauthenticated with error', () => {
    const authenticating: GameState = { ...initialGameState, phase: 'Authenticating' };
    const state = gameReducer(authenticating, { type: 'AUTH_FAIL', error: 'Failed' });

    expect(state.phase).toBe('Unauthenticated');
    expect(state.error).toBe('Failed');
  });

  it('LOGOUT resets to initial state', () => {
    const ready: GameState = {
      ...initialGameState,
      phase: 'Ready',
      userId: 'u1',
      walletBalance: 500,
    };
    const state = gameReducer(ready, { type: 'LOGOUT' });
    expect(state).toEqual(initialGameState);
  });

  it('SET_WAGER updates wager amount', () => {
    const ready: GameState = { ...initialGameState, phase: 'Ready' };
    const state = gameReducer(ready, { type: 'SET_WAGER', amount: 500 });
    expect(state.wagerAmount).toBe(500);
  });

  it('SPIN_REQUESTED transitions to SpinRequested', () => {
    const ready: GameState = { ...initialGameState, phase: 'Ready' };
    const state = gameReducer(ready, { type: 'SPIN_REQUESTED' });
    expect(state.phase).toBe('SpinRequested');
    expect(state.error).toBeNull();
  });

  it('SPIN_RESULT transitions to AnimatingResult with data', () => {
    const spinning: GameState = { ...initialGameState, phase: 'SpinRequested' };
    const result: SpinResultDto = {
      spinId: 's1',
      status: 'ResolvedWin',
      walletBalance: 1100,
      wagerAmount: 100,
      totalWinAmount: 200,
      freeSpinsAwarded: 0,
      remainingFreeSpins: 0,
      gameConfigVersion: 'v1.0.0',
      grid: [['J', 'Q', 'K', 'A'], ['J', 'Q', 'K', 'A'], ['J', 'Q', 'K', 'A'], ['J', 'Q', 'K', 'A'], ['J', 'Q', 'K', 'A']],
      winningPaylines: [{ lineNumber: 1, amount: 200, positions: [[0, 0], [1, 0], [2, 0]], symbol: 'J', matchCount: 3 }],
      jackpotSnapshot: 500000,
    };

    const state = gameReducer(spinning, { type: 'SPIN_RESULT', result });
    expect(state.phase).toBe('AnimatingResult');
    expect(state.walletBalance).toBe(1100);
    expect(state.lastSpinResult).toBe(result);
    expect(state.jackpotValue).toBe(500000);
  });

  it('SPIN_RESULT sets reelsStopped to false', () => {
    const spinning: GameState = { ...initialGameState, phase: 'SpinRequested', reelsStopped: true };
    const result: SpinResultDto = {
      spinId: 's1',
      status: 'ResolvedWin',
      walletBalance: 1100,
      wagerAmount: 100,
      totalWinAmount: 200,
      freeSpinsAwarded: 0,
      remainingFreeSpins: 0,
      gameConfigVersion: 'v1.0.0',
      grid: [['J', 'Q', 'K', 'A'], ['J', 'Q', 'K', 'A'], ['J', 'Q', 'K', 'A'], ['J', 'Q', 'K', 'A'], ['J', 'Q', 'K', 'A']],
      winningPaylines: [],
      jackpotSnapshot: 0,
    };
    const state = gameReducer(spinning, { type: 'SPIN_RESULT', result });
    expect(state.reelsStopped).toBe(false);
  });

  it('REELS_STOPPED sets reelsStopped to true', () => {
    const animating: GameState = { ...initialGameState, phase: 'AnimatingResult', reelsStopped: false };
    const state = gameReducer(animating, { type: 'REELS_STOPPED' });
    expect(state.reelsStopped).toBe(true);
  });

  it('ANIMATION_COMPLETE transitions to Ready (no free spins)', () => {
    const animating: GameState = { ...initialGameState, phase: 'AnimatingResult', freeSpinsRemaining: 0 };
    const state = gameReducer(animating, { type: 'ANIMATION_COMPLETE' });
    expect(state.phase).toBe('Ready');
  });

  it('ANIMATION_COMPLETE transitions to FreeSpinSequence when free spins remain', () => {
    const animating: GameState = { ...initialGameState, phase: 'AnimatingResult', freeSpinsRemaining: 5 };
    const state = gameReducer(animating, { type: 'ANIMATION_COMPLETE' });
    expect(state.phase).toBe('FreeSpinSequence');
  });

  it('TOP_OFF_SUCCESS updates balance and canTopOff', () => {
    const ready: GameState = { ...initialGameState, phase: 'Ready', walletBalance: 50, canTopOff: true };
    const state = gameReducer(ready, { type: 'TOP_OFF_SUCCESS', newBalance: 1050 });
    expect(state.walletBalance).toBe(1050);
    expect(state.canTopOff).toBe(false);
  });

  it('JACKPOT_UPDATE updates jackpot value', () => {
    const state = gameReducer(initialGameState, { type: 'JACKPOT_UPDATE', value: 999999 });
    expect(state.jackpotValue).toBe(999999);
  });

  it('SET_ERROR sets error and transitions to Ready', () => {
    const spinning: GameState = { ...initialGameState, phase: 'SpinRequested' };
    const state = gameReducer(spinning, { type: 'SET_ERROR', error: 'Something broke' });
    expect(state.phase).toBe('Ready');
    expect(state.error).toBe('Something broke');
  });

  it('CLEAR_ERROR clears error', () => {
    const withError: GameState = { ...initialGameState, error: 'oops' };
    const state = gameReducer(withError, { type: 'CLEAR_ERROR' });
    expect(state.error).toBeNull();
  });
});
