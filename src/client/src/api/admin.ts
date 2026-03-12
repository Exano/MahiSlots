import type { ApiError, ReconciliationResult } from '../types/api';

export interface AdjustWalletResult {
  adjustmentId: string;
  newBalance: number;
  amount: number;
}

export interface AdminSearchResult {
  userId: string;
  displayName: string;
  role: string;
  walletBalance: number;
  canTopOff: boolean;
}

async function adminRequest<T>(path: string, options: RequestInit = {}): Promise<T> {
  const response = await fetch(path, {
    ...options,
    credentials: 'include',
    headers: {
      'Content-Type': 'application/json',
      ...options.headers,
    },
  });

  if (!response.ok) {
    let errorBody: ApiError;
    try {
      errorBody = await response.json();
    } catch {
      errorBody = { errorCode: 'UNKNOWN', message: response.statusText };
    }
    throw new Error(errorBody.message);
  }

  return response.json();
}

export function adjustWallet(
  targetUserId: string,
  amount: number,
  reason: string,
): Promise<AdjustWalletResult> {
  return adminRequest('/api/admin/wallet-adjustments', {
    method: 'POST',
    body: JSON.stringify({ targetUserId, amount, reason }),
  });
}

export function runReconciliation(): Promise<ReconciliationResult> {
  return adminRequest('/api/admin/reconciliation', {
    method: 'POST',
  });
}
