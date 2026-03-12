import { useCallback, useEffect, useState } from 'react';
import { getSpinHistory } from '../../api/client';
import type { SpinHistoryEntry } from '../../types/api';
import './SpinHistory.css';

export function SpinHistory() {
  const [spins, setSpins] = useState<SpinHistoryEntry[]>([]);
  const [hasMore, setHasMore] = useState(false);
  const [loading, setLoading] = useState(false);

  const loadSpins = useCallback(async (before?: string) => {
    setLoading(true);
    try {
      const result = await getSpinHistory(before);
      setSpins((prev) => (before ? [...prev, ...result.items] : result.items));
      setHasMore(result.hasMore);
    } catch {
      // Silently handle — non-critical UI
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadSpins();
  }, [loadSpins]);

  const handleLoadMore = () => {
    const last = spins[spins.length - 1];
    if (last) loadSpins(last.createdAt);
  };

  if (spins.length === 0 && !loading) {
    return <div className="history-empty">No spins yet. Give it a try!</div>;
  }

  return (
    <div className="spin-history">
      <h3 className="history-title">Spin History</h3>
      <div className="history-list">
        {spins.map((spin) => (
          <div key={spin.spinId} className={`history-item ${spin.totalWinAmount > 0 ? 'win' : 'loss'}`}>
            <div className="history-wager">-{spin.wagerAmount}</div>
            <div className="history-result">
              {spin.totalWinAmount > 0 ? `+${spin.totalWinAmount}` : '—'}
            </div>
            <div className="history-time">
              {new Date(spin.createdAt).toLocaleTimeString()}
            </div>
          </div>
        ))}
      </div>
      {hasMore && (
        <button className="load-more-btn" onClick={handleLoadMore} disabled={loading}>
          {loading ? 'Loading...' : 'Load More'}
        </button>
      )}
    </div>
  );
}
