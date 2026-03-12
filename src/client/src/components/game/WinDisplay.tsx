import { useEffect, useState } from 'react';
import { useGame } from '../../state/GameContext';
import './WinDisplay.css';

export function WinDisplay() {
  const { state, dispatch } = useGame();
  const [visible, setVisible] = useState(false);

  const result = state.lastSpinResult;
  const isWin = result && result.totalWinAmount > 0;
  const isBigWin = isWin && result.totalWinAmount > result.wagerAmount * 10;

  useEffect(() => {
    if (state.phase !== 'AnimatingResult' || !state.reelsStopped) return;

    setVisible(true);

    let displayDuration: number;
    if (!isWin) {
      displayDuration = 1500;
    } else if (isBigWin) {
      displayDuration = 5000;
    } else {
      displayDuration = 3000;
    }

    const timer = setTimeout(() => {
      setVisible(false);
      dispatch({ type: 'ANIMATION_COMPLETE' });
    }, displayDuration);

    return () => clearTimeout(timer);
  }, [state.phase, state.reelsStopped, dispatch, isWin, isBigWin]);

  if (!visible || !result) return null;

  const className = `win-display ${isWin ? 'win' : 'loss'}${isBigWin ? ' big-win' : ''}`;

  return (
    <div className={className}>
      {isWin ? (
        <>
          <span className="win-label">{isBigWin ? 'BIG WIN!' : 'WIN!'}</span>
          <span className={`win-amount${isBigWin ? ' big-win-amount' : ''}`}>
            +{result.totalWinAmount.toLocaleString()}
          </span>
          {result.freeSpinsAwarded > 0 && (
            <span className="free-spins-badge">
              +{result.freeSpinsAwarded} Free Spins!
            </span>
          )}
          {(result.winningPaylines?.length ?? 0) > 0 && (
            <span className="payline-count">
              {result.winningPaylines!.length} payline{result.winningPaylines!.length > 1 ? 's' : ''}
            </span>
          )}
        </>
      ) : (
        <span className="loss-label">No Win</span>
      )}
    </div>
  );
}
