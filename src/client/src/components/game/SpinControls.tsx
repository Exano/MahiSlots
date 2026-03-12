import { useCallback } from 'react';
import { useGame } from '../../state/GameContext';
import { executeSpin } from '../../api/client';
import { ApiClientError } from '../../api/client';
import './SpinControls.css';

const WAGER_OPTIONS = [10, 25, 50, 100, 250, 500, 1000];

export function SpinControls() {
  const { state, dispatch } = useGame();

  const isFreeSpinPhase = state.phase === 'FreeSpinSequence';
  const canSpin =
    (state.phase === 'Ready' && state.walletBalance >= state.wagerAmount) ||
    isFreeSpinPhase;

  const handleSpin = useCallback(async () => {
    if (!canSpin) return;

    dispatch({ type: isFreeSpinPhase ? 'FREE_SPIN_START' : 'SPIN_REQUESTED' });

    try {
      const result = await executeSpin('classic-5x4', state.wagerAmount);
      dispatch({ type: 'SPIN_RESULT', result });
    } catch (err) {
      const msg = err instanceof ApiClientError ? err.message : 'Spin failed';
      dispatch({ type: 'SET_ERROR', error: msg });
    }
  }, [canSpin, isFreeSpinPhase, dispatch, state.wagerAmount]);

  const handleWagerChange = useCallback(
    (amount: number) => {
      dispatch({ type: 'SET_WAGER', amount });
    },
    [dispatch],
  );

  return (
    <div className="spin-controls">
      <div className="wager-selector">
        <span className="wager-label">Wager</span>
        <div className="wager-options">
          {WAGER_OPTIONS.map((amount) => (
            <button
              key={amount}
              className={`wager-btn ${state.wagerAmount === amount ? 'active' : ''}`}
              onClick={() => handleWagerChange(amount)}
              disabled={state.phase !== 'Ready'}
            >
              {amount}
            </button>
          ))}
        </div>
      </div>

      <button
        className={`spin-btn ${state.phase === 'SpinRequested' ? 'spinning' : ''}`}
        onClick={handleSpin}
        disabled={!canSpin}
      >
        {state.phase === 'SpinRequested'
          ? 'SPINNING...'
          : state.freeSpinsRemaining > 0
            ? `FREE SPIN (${state.freeSpinsRemaining})`
            : 'SPIN'}
      </button>

      {state.error && (
        <div className="spin-error">
          <span>{state.error}</span>
          <button onClick={() => dispatch({ type: 'CLEAR_ERROR' })}>Dismiss</button>
        </div>
      )}
    </div>
  );
}
