import { http, HttpResponse } from 'msw';

export const handlers = [
  // Auth
  http.post('/api/auth/google/exchange', () => {
    return HttpResponse.json({
      sessionId: '00000000-0000-0000-0000-000000000001',
      userId: '00000000-0000-0000-0000-000000000002',
      displayName: 'Test Player',
    });
  }),

  // Me
  http.get('/api/me', () => {
    return HttpResponse.json({
      userId: '00000000-0000-0000-0000-000000000002',
      displayName: 'Test Player',
      role: 'Player',
      walletBalance: 1000,
      canTopOff: false,
    });
  }),

  // Wallet top-off
  http.post('/api/wallet/top-off', () => {
    return HttpResponse.json({
      newBalance: 1000,
      amountAdded: 1000,
    });
  }),

  // Wallet ledger
  http.get('/api/wallet/ledger', () => {
    return HttpResponse.json({
      items: [
        {
          ledgerEntryId: '00000000-0000-0000-0000-000000000010',
          eventType: 'TopOff',
          amount: 1000,
          balanceBefore: 0,
          balanceAfter: 1000,
          spinId: null,
          createdAt: '2026-03-09T00:00:00Z',
        },
      ],
      hasMore: false,
    });
  }),

  // Spins
  http.post('/api/spins', () => {
    return HttpResponse.json({
      spinId: '00000000-0000-0000-0000-000000000020',
      status: 'ResolvedWin',
      walletBalance: 1100,
      wagerAmount: 100,
      totalWinAmount: 200,
      freeSpinsAwarded: 0,
      remainingFreeSpins: 0,
      gameConfigVersion: 'v1.0.0',
      grid: [
        ['J', 'Q', 'K', 'A'],
        ['J', 'Q', 'K', 'A'],
        ['J', 'Q', 'K', 'A'],
        ['J', 'Q', 'K', 'A'],
        ['J', 'Q', 'K', 'A'],
      ],
      winningPaylines: [
        {
          lineNumber: 1,
          amount: 200,
          positions: [[0, 0], [1, 0], [2, 0], [3, 0], [4, 0]],
          symbol: 'J',
          matchCount: 5,
        },
      ],
      jackpotSnapshot: 500000,
    });
  }),

  // Spin history
  http.get('/api/spins/history', () => {
    return HttpResponse.json({
      items: [
        {
          spinId: '00000000-0000-0000-0000-000000000020',
          machineId: 'classic-v1',
          wagerAmount: 100,
          totalWinAmount: 200,
          freeSpinsAwarded: 0,
          status: 'ResolvedWin',
          gameConfigVersion: 'v1.0.0',
          createdAt: '2026-03-09T00:00:00Z',
        },
      ],
      hasMore: false,
    });
  }),

  // Jackpot
  http.get('/api/jackpot', () => {
    return HttpResponse.json({
      currentValue: 1000000,
      updatedAt: '2026-03-09T00:00:00Z',
    });
  }),

  // Admin wallet adjustment
  http.post('/api/admin/wallet-adjustments', () => {
    return HttpResponse.json({
      adjustmentId: '00000000-0000-0000-0000-000000000030',
      newBalance: 1500,
      amount: 500,
    });
  }),

  // Admin reconciliation
  http.post('/api/admin/reconciliation', () => {
    return HttpResponse.json({
      totalWallets: 1,
      mismatchCount: 0,
      mismatches: [],
    });
  }),
];
