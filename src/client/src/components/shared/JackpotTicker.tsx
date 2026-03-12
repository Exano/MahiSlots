import { useEffect, useRef } from 'react';
import { useGame } from '../../state/GameContext';
import { getJackpot } from '../../api/client';
import './JackpotTicker.css';

const TICK_RATE_PER_SECOND = 10_00; // $10/second in cents
const SYNC_INTERVAL_MS = 60_000;

export function JackpotTicker() {
  const { state, dispatch } = useGame();
  const displayRef = useRef<HTMLSpanElement>(null);
  const valueRef = useRef(state.jackpotValue);

  // Sync from server periodically
  useEffect(() => {
    let mounted = true;

    const sync = async () => {
      try {
        const data = await getJackpot();
        if (mounted) {
          valueRef.current = data.currentValue;
          dispatch({ type: 'JACKPOT_UPDATE', value: data.currentValue });
        }
      } catch {
        // Silently fail — cosmetic feature
      }
    };

    sync();
    const interval = setInterval(sync, SYNC_INTERVAL_MS);
    return () => {
      mounted = false;
      clearInterval(interval);
    };
  }, [dispatch]);

  // Update from spin results
  useEffect(() => {
    if (state.jackpotValue > 0) {
      valueRef.current = state.jackpotValue;
    }
  }, [state.jackpotValue]);

  // Client-side tick animation
  useEffect(() => {
    let animFrameId: number;
    let lastTime = performance.now();

    const tick = (now: number) => {
      const delta = (now - lastTime) / 1000;
      lastTime = now;
      valueRef.current += TICK_RATE_PER_SECOND * delta;

      if (displayRef.current) {
        displayRef.current.textContent = formatJackpot(valueRef.current);
      }

      animFrameId = requestAnimationFrame(tick);
    };

    animFrameId = requestAnimationFrame(tick);
    return () => cancelAnimationFrame(animFrameId);
  }, []);

  return (
    <div className="jackpot-ticker">
      <span className="jackpot-label">JACKPOT</span>
      <span ref={displayRef} className="jackpot-value">
        {formatJackpot(state.jackpotValue)}
      </span>
    </div>
  );
}

function formatJackpot(cents: number): string {
  return '$' + (cents / 100).toLocaleString('en-US', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  });
}
