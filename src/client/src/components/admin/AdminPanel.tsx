import { useState, useCallback } from 'react';
import { adjustWallet } from '../../api/admin';
import './AdminPanel.css';

export function AdminPanel() {
  const [targetUserId, setTargetUserId] = useState('');
  const [amount, setAmount] = useState('');
  const [reason, setReason] = useState('');
  const [result, setResult] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  const handleSubmit = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    setResult(null);

    const parsedAmount = parseInt(amount, 10);
    if (!targetUserId.trim() || isNaN(parsedAmount) || parsedAmount === 0 || !reason.trim()) {
      setError('All fields are required. Amount must be non-zero.');
      return;
    }

    setSubmitting(true);
    try {
      const res = await adjustWallet(targetUserId.trim(), parsedAmount, reason.trim());
      setResult(`Adjustment applied. New balance: ${res.newBalance}. Amount: ${res.amount > 0 ? '+' : ''}${res.amount}`);
      setAmount('');
      setReason('');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Adjustment failed');
    } finally {
      setSubmitting(false);
    }
  }, [targetUserId, amount, reason]);

  return (
    <div className="admin-panel">
      <h2 className="admin-title">Admin: Wallet Adjustment</h2>
      <form className="admin-form" onSubmit={handleSubmit}>
        <div className="form-group">
          <label htmlFor="target-user">Target User ID</label>
          <input
            id="target-user"
            type="text"
            value={targetUserId}
            onChange={(e) => setTargetUserId(e.target.value)}
            placeholder="Enter user UUID"
          />
        </div>

        <div className="form-group">
          <label htmlFor="amount">Amount (positive = credit, negative = debit)</label>
          <input
            id="amount"
            type="number"
            value={amount}
            onChange={(e) => setAmount(e.target.value)}
            placeholder="e.g. 500 or -200"
          />
        </div>

        <div className="form-group">
          <label htmlFor="reason">Reason</label>
          <textarea
            id="reason"
            value={reason}
            onChange={(e) => setReason(e.target.value)}
            placeholder="Required audit reason"
            rows={2}
          />
        </div>

        <button type="submit" className="admin-submit" disabled={submitting}>
          {submitting ? 'Submitting...' : 'Apply Adjustment'}
        </button>
      </form>

      {error && <div className="admin-error">{error}</div>}
      {result && <div className="admin-success">{result}</div>}
    </div>
  );
}
