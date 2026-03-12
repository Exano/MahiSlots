import { useCallback, useState } from 'react';
import { useGame } from '../../state/GameContext';
import { topOffWallet } from '../../api/client';
import { ApiClientError } from '../../api/client';
import './WalletDisplay.css';

export function WalletDisplay() {
  const { state, dispatch } = useGame();
  const [isTopping, setIsTopping] = useState(false);

  const handleTopOff = useCallback(async () => {
    if (isTopping) return;
    setIsTopping(true);
    try {
      const result = await topOffWallet();
      dispatch({ type: 'TOP_OFF_SUCCESS', newBalance: result.newBalance });
    } catch (err) {
      const msg = err instanceof ApiClientError ? err.message : 'Top-off failed';
      dispatch({ type: 'SET_ERROR', error: msg });
    } finally {
      setIsTopping(false);
    }
  }, [dispatch, isTopping]);

  return (
    <div className="wallet-display">
      <div className="wallet-balance">
        <span className="wallet-label">Credits</span>
        <span className="wallet-amount">{state.walletBalance.toLocaleString()}</span>
      </div>
      {state.canTopOff && (
        <button
          className="topoff-btn"
          onClick={handleTopOff}
          disabled={isTopping || state.phase === 'SpinRequested'}
        >
          {isTopping ? 'Topping Off...' : '+ Free Credits'}
        </button>
      )}
    </div>
  );
}
