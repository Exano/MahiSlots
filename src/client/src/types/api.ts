// --- Enums (mirror backend) ---

export type SpinStatus = 'Pending' | 'WagerPosted' | 'ResolvedWin' | 'ResolvedLoss' | 'Failed' | 'Refunded';

export type SymbolType =
  | 'J' | 'Q' | 'K' | 'A'
  | 'Premium1' | 'Premium2' | 'Premium3' | 'Premium4'
  | 'Wild' | 'Scatter';

export type LedgerEventType =
  | 'TopOff' | 'SpinBet' | 'SpinWin' | 'FreeSpinWin'
  | 'AdminAdjustmentPlus' | 'AdminAdjustmentMinus' | 'Refund';

// --- Auth ---

export interface ExchangeGoogleAuthResult {
  sessionId: string;
  userId: string;
  displayName: string;
}

// --- User ---

export interface CurrentUserResult {
  userId: string;
  displayName: string;
  role: string;
  walletBalance: number;
  canTopOff: boolean;
}

// --- Wallet ---

export interface TopOffResult {
  newBalance: number;
  amountAdded: number;
}

export interface WalletLedgerEntry {
  ledgerEntryId: string;
  eventType: string;
  amount: number;
  balanceBefore: number;
  balanceAfter: number;
  spinId: string | null;
  createdAt: string;
}

export interface WalletLedgerResult {
  items: WalletLedgerEntry[];
  hasMore: boolean;
}

// --- Spin ---

export interface PaylineResult {
  lineNumber: number;
  amount: number;
  positions: number[][];
  symbol: SymbolType;
  matchCount: number;
}

export interface SpinResultDto {
  spinId: string;
  status: string;
  walletBalance: number;
  wagerAmount: number;
  totalWinAmount: number;
  freeSpinsAwarded: number;
  remainingFreeSpins: number;
  gameConfigVersion: string;
  grid: SymbolType[][] | null;
  winningPaylines: PaylineResult[] | null;
  jackpotSnapshot: number;
}

export interface SpinHistoryEntry {
  spinId: string;
  machineId: string;
  wagerAmount: number;
  totalWinAmount: number;
  freeSpinsAwarded: number;
  status: string;
  gameConfigVersion: string;
  createdAt: string;
}

export interface SpinHistoryResult {
  items: SpinHistoryEntry[];
  hasMore: boolean;
}

// --- Jackpot ---

export interface JackpotResponse {
  currentValue: number;
  updatedAt: string;
}

// --- Admin ---

export interface WalletMismatch {
  walletId: string;
  userId: string;
  snapshotBalance: number;
  ledgerSum: number;
  discrepancy: number;
}

export interface ReconciliationResult {
  totalWallets: number;
  mismatchCount: number;
  mismatches: WalletMismatch[];
}

// --- API Error ---

export interface ApiError {
  errorCode: string;
  message: string;
}
