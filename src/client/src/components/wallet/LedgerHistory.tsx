import { useCallback, useEffect, useState } from 'react';
import { getWalletLedger } from '../../api/client';
import type { WalletLedgerEntry } from '../../types/api';
import './LedgerHistory.css';

export function LedgerHistory() {
  const [entries, setEntries] = useState<WalletLedgerEntry[]>([]);
  const [hasMore, setHasMore] = useState(false);
  const [loading, setLoading] = useState(false);

  const loadEntries = useCallback(async (before?: string) => {
    setLoading(true);
    try {
      const result = await getWalletLedger(before);
      setEntries((prev) => (before ? [...prev, ...result.items] : result.items));
      setHasMore(result.hasMore);
    } catch {
      // Non-critical UI
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadEntries();
  }, [loadEntries]);

  const handleLoadMore = () => {
    const last = entries[entries.length - 1];
    if (last) loadEntries(last.createdAt);
  };

  const formatEvent = (type: string) => {
    const labels: Record<string, string> = {
      TopOff: 'Top Off',
      SpinBet: 'Spin Bet',
      SpinWin: 'Spin Win',
      FreeSpinWin: 'Free Spin Win',
      AdminAdjustmentPlus: 'Admin +',
      AdminAdjustmentMinus: 'Admin -',
      Refund: 'Refund',
    };
    return labels[type] ?? type;
  };

  return (
    <div className="ledger-history">
      <h3 className="ledger-title">Ledger</h3>
      <div className="ledger-list">
        {entries.map((entry) => (
          <div key={entry.ledgerEntryId} className={`ledger-item ${entry.amount > 0 ? 'credit' : 'debit'}`}>
            <span className="ledger-event">{formatEvent(entry.eventType)}</span>
            <span className="ledger-amount">
              {entry.amount > 0 ? '+' : ''}{entry.amount}
            </span>
            <span className="ledger-balance">{entry.balanceAfter}</span>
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
