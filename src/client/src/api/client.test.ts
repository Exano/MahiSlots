import { describe, it, expect, vi } from 'vitest';
import { http, HttpResponse } from 'msw';
import { server } from '../test/mocks/server';
import {
  exchangeGoogleAuth,
  getCurrentUser,
  topOffWallet,
  getWalletLedger,
  executeSpin,
  getSpinHistory,
  getJackpot,
  ApiClientError,
} from './client';

describe('exchangeGoogleAuth', () => {
  it('parses response correctly with no isNewUser', async () => {
    const result = await exchangeGoogleAuth('test-token');
    expect(result.sessionId).toBe('00000000-0000-0000-0000-000000000001');
    expect(result.userId).toBe('00000000-0000-0000-0000-000000000002');
    expect(result.displayName).toBe('Test Player');
    expect('isNewUser' in result).toBe(false);
  });
});

describe('getCurrentUser', () => {
  it('returns all expected fields', async () => {
    const result = await getCurrentUser();
    expect(result.userId).toBe('00000000-0000-0000-0000-000000000002');
    expect(result.displayName).toBe('Test Player');
    expect(result.role).toBe('Player');
    expect(typeof result.walletBalance).toBe('number');
    expect(typeof result.canTopOff).toBe('boolean');
  });
});

describe('topOffWallet', () => {
  it('returns newBalance and amountAdded as numbers', async () => {
    const result = await topOffWallet();
    expect(typeof result.newBalance).toBe('number');
    expect(typeof result.amountAdded).toBe('number');
    expect(result.newBalance).toBe(1000);
    expect(result.amountAdded).toBe(1000);
  });
});

describe('getWalletLedger', () => {
  it('returns items array with correct fields and hasMore', async () => {
    const result = await getWalletLedger();
    expect(Array.isArray(result.items)).toBe(true);
    expect(typeof result.hasMore).toBe('boolean');
    expect(result.items.length).toBeGreaterThan(0);

    const item = result.items[0];
    expect(item.ledgerEntryId).toBeDefined();
    expect(item.eventType).toBeDefined();
    expect(typeof item.amount).toBe('number');
    expect(typeof item.balanceBefore).toBe('number');
    expect(typeof item.balanceAfter).toBe('number');
    expect(item.createdAt).toBeDefined();
    expect('spinId' in item).toBe(true);
  });
});

describe('executeSpin', () => {
  it('returns full SpinResultDto with nested grid and paylines', async () => {
    const result = await executeSpin('classic-v1', 100);
    expect(result.spinId).toBeDefined();
    expect(result.status).toBe('ResolvedWin');
    expect(typeof result.walletBalance).toBe('number');
    expect(typeof result.wagerAmount).toBe('number');
    expect(typeof result.totalWinAmount).toBe('number');
    expect(typeof result.freeSpinsAwarded).toBe('number');
    expect(typeof result.remainingFreeSpins).toBe('number');
    expect(result.gameConfigVersion).toBeDefined();
    expect(Array.isArray(result.grid)).toBe(true);
    expect(Array.isArray(result.winningPaylines)).toBe(true);
    expect(typeof result.jackpotSnapshot).toBe('number');
  });

  it('grid contains string symbols not numbers', async () => {
    const result = await executeSpin('classic-v1', 100);
    expect(result.grid).not.toBeNull();
    const firstSymbol = result.grid![0][0];
    expect(typeof firstSymbol).toBe('string');
  });

  it('payline fields match contract', async () => {
    const result = await executeSpin('classic-v1', 100);
    expect(result.winningPaylines).not.toBeNull();
    const payline = result.winningPaylines![0];
    expect(typeof payline.lineNumber).toBe('number');
    expect(typeof payline.amount).toBe('number');
    expect(Array.isArray(payline.positions)).toBe(true);
    expect(typeof payline.symbol).toBe('string');
    expect(typeof payline.matchCount).toBe('number');
  });
});

describe('getSpinHistory', () => {
  it('returns items array with hasMore and correct fields', async () => {
    const result = await getSpinHistory();
    expect(Array.isArray(result.items)).toBe(true);
    expect(typeof result.hasMore).toBe('boolean');
    expect(result.items.length).toBeGreaterThan(0);

    const item = result.items[0];
    expect(item.spinId).toBeDefined();
    expect(item.machineId).toBeDefined();
    expect(typeof item.wagerAmount).toBe('number');
    expect(typeof item.totalWinAmount).toBe('number');
    expect(item.status).toBeDefined();
    expect(item.createdAt).toBeDefined();
  });
});

describe('getJackpot', () => {
  it('returns currentValue and updatedAt', async () => {
    const result = await getJackpot();
    expect(typeof result.currentValue).toBe('number');
    expect(result.updatedAt).toBeDefined();
  });
});

describe('error handling', () => {
  it('401 throws ApiClientError', async () => {
    server.use(
      http.get('/api/me', () =>
        HttpResponse.json(
          { errorCode: 'UNAUTHORIZED', message: 'Not authenticated' },
          { status: 401 },
        ),
      ),
    );

    await expect(getCurrentUser()).rejects.toThrow(ApiClientError);
  });

  it('400 with body includes errorCode', async () => {
    server.use(
      http.post('/api/spins', () =>
        HttpResponse.json(
          { errorCode: 'INVALID_WAGER', message: 'Bad wager' },
          { status: 400 },
        ),
      ),
    );

    try {
      await executeSpin('classic-v1', 0);
      expect.fail('Should have thrown');
    } catch (e) {
      expect(e).toBeInstanceOf(ApiClientError);
      expect((e as ApiClientError).errorCode).toBe('INVALID_WAGER');
    }
  });

  it('401 dispatches unauthenticated event', async () => {
    server.use(
      http.get('/api/me', () => HttpResponse.json(null, { status: 401 })),
    );

    const handler = vi.fn();
    window.addEventListener('mahislots:unauthenticated', handler);

    try {
      await getCurrentUser();
    } catch {
      // expected
    }

    expect(handler).toHaveBeenCalled();
    window.removeEventListener('mahislots:unauthenticated', handler);
  });

  it('executeSpin sends correct request body', async () => {
    let capturedBody: Record<string, unknown> | null = null;

    server.use(
      http.post('/api/spins', async ({ request }) => {
        capturedBody = (await request.json()) as Record<string, unknown>;
        return HttpResponse.json({
          spinId: 'test',
          status: 'ResolvedLoss',
          walletBalance: 900,
          wagerAmount: 100,
          totalWinAmount: 0,
          freeSpinsAwarded: 0,
          remainingFreeSpins: 0,
          gameConfigVersion: 'v1.0.0',
          grid: [['J', 'J', 'J', 'J'], ['Q', 'Q', 'Q', 'Q'], ['K', 'K', 'K', 'K'], ['A', 'A', 'A', 'A'], ['J', 'J', 'J', 'J']],
          winningPaylines: [],
          jackpotSnapshot: 0,
        });
      }),
    );

    await executeSpin('classic-v1', 100);
    expect(capturedBody).not.toBeNull();
    expect(capturedBody!.machineId).toBe('classic-v1');
    expect(capturedBody!.wagerAmount).toBe(100);
    expect(capturedBody!.idempotencyKey).toBeDefined();
  });
});
