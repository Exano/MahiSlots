import type {
  ApiError,
  CurrentUserResult,
  ExchangeGoogleAuthResult,
  JackpotResponse,
  SpinHistoryResult,
  SpinResultDto,
  TopOffResult,
  WalletLedgerResult,
} from '../types/api';

class ApiClientError extends Error {
  readonly status: number;
  readonly errorCode: string;

  constructor(status: number, errorCode: string, message: string) {
    super(message);
    this.name = 'ApiClientError';
    this.status = status;
    this.errorCode = errorCode;
  }
}

async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const response = await fetch(path, {
    ...options,
    credentials: 'include',
    headers: {
      'Content-Type': 'application/json',
      ...options.headers,
    },
  });

  if (!response.ok) {
    if (response.status === 401) {
      window.dispatchEvent(new CustomEvent('mahislots:unauthenticated'));
    }

    let errorBody: ApiError;
    try {
      errorBody = await response.json();
    } catch {
      errorBody = { errorCode: 'UNKNOWN', message: response.statusText };
    }

    throw new ApiClientError(response.status, errorBody.errorCode, errorBody.message);
  }

  return response.json();
}

function generateIdempotencyKey(): string {
  return crypto.randomUUID();
}

// --- Auth ---

export function exchangeGoogleAuth(idToken: string): Promise<ExchangeGoogleAuthResult> {
  return request('/api/auth/google/exchange', {
    method: 'POST',
    body: JSON.stringify({ idToken }),
  });
}

// --- User ---

export function getCurrentUser(): Promise<CurrentUserResult> {
  return request('/api/me');
}

// --- Wallet ---

export function topOffWallet(): Promise<TopOffResult> {
  return request('/api/wallet/top-off', {
    method: 'POST',
    body: JSON.stringify({ idempotencyKey: generateIdempotencyKey() }),
  });
}

export function getWalletLedger(before?: string, limit = 20): Promise<WalletLedgerResult> {
  const params = new URLSearchParams({ limit: limit.toString() });
  if (before) params.set('before', before);
  return request(`/api/wallet/ledger?${params}`);
}

// --- Spins ---

export function executeSpin(machineId: string, wagerAmount: number): Promise<SpinResultDto> {
  return request('/api/spins', {
    method: 'POST',
    body: JSON.stringify({
      machineId,
      wagerAmount,
      idempotencyKey: generateIdempotencyKey(),
    }),
  });
}

export function getSpinHistory(before?: string, limit = 20): Promise<SpinHistoryResult> {
  const params = new URLSearchParams({ limit: limit.toString() });
  if (before) params.set('before', before);
  return request(`/api/spins/history?${params}`);
}

// --- Jackpot ---

export function getJackpot(): Promise<JackpotResponse> {
  return request('/api/jackpot');
}

export { ApiClientError };
