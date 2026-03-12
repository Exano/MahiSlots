import { describe, it, expect } from 'vitest';
import { http, HttpResponse } from 'msw';
import { server } from '../test/mocks/server';
import { adjustWallet, runReconciliation } from './admin';

describe('adjustWallet', () => {
  it('parses adjustmentId, newBalance, amount', async () => {
    const result = await adjustWallet('user-1', 500, 'Test credit');
    expect(result.adjustmentId).toBe('00000000-0000-0000-0000-000000000030');
    expect(typeof result.newBalance).toBe('number');
    expect(result.newBalance).toBe(1500);
    expect(typeof result.amount).toBe('number');
    expect(result.amount).toBe(500);
  });

  it('sends correct request body', async () => {
    let capturedBody: Record<string, unknown> | null = null;

    server.use(
      http.post('/api/admin/wallet-adjustments', async ({ request }) => {
        capturedBody = (await request.json()) as Record<string, unknown>;
        return HttpResponse.json({
          adjustmentId: 'test-id',
          newBalance: 600,
          amount: 100,
        });
      }),
    );

    await adjustWallet('target-user-id', 100, 'Test reason');
    expect(capturedBody).not.toBeNull();
    expect(capturedBody!.targetUserId).toBe('target-user-id');
    expect(capturedBody!.amount).toBe(100);
    expect(capturedBody!.reason).toBe('Test reason');
  });

  it('throws on error response', async () => {
    server.use(
      http.post('/api/admin/wallet-adjustments', () =>
        HttpResponse.json(
          { errorCode: 'FORBIDDEN', message: 'Not admin' },
          { status: 403 },
        ),
      ),
    );

    await expect(adjustWallet('user-1', 100, 'Fail')).rejects.toThrow();
  });
});

describe('runReconciliation', () => {
  it('parses reconciliation result', async () => {
    const result = await runReconciliation();
    expect(typeof result.totalWallets).toBe('number');
    expect(typeof result.mismatchCount).toBe('number');
    expect(Array.isArray(result.mismatches)).toBe(true);
  });
});
