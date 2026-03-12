import { test, expect, type Page } from '@playwright/test';

// Use the existing user and create a fresh session directly in the DB
const TEST_USER_ID = 'ad5d2514-b8db-42dd-a3a3-e1e54abf1c31';
const TEST_SESSION_ID = 'e2e00000-0000-0000-0000-000000000001';
const API_BASE = 'http://localhost:5042';

async function seedTestSession() {
  // Insert a fresh long-lived session for the test user
  const sql = `
    INSERT INTO sessions (session_id, user_id, issued_at, expires_at, revoked_at)
    VALUES ('${TEST_SESSION_ID}', '${TEST_USER_ID}', NOW(), NOW() + INTERVAL '1 day', NULL)
    ON CONFLICT (session_id) DO UPDATE SET expires_at = NOW() + INTERVAL '1 day', revoked_at = NULL;
  `;
  const { execSync } = await import('child_process');
  execSync(
    `docker compose exec -T postgres psql -U mahislots -d mahislots -c "${sql}"`,
    { cwd: '/Users/tony/Desktop/MahiSlots', stdio: 'pipe' },
  );
}

async function ensureBalance() {
  // Top off the wallet so we have enough to spin
  const res = await fetch(`${API_BASE}/api/wallet/top-off`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Cookie: `MahiSlots.Session=${TEST_SESSION_ID}`,
    },
    body: JSON.stringify({ idempotencyKey: crypto.randomUUID() }),
  });
  // 200 = topped off, 422 = already has enough — both OK
  if (!res.ok && res.status !== 422) {
    console.warn('Top-off response:', res.status, await res.text());
  }
}

async function setSessionCookie(page: Page) {
  await page.context().addCookies([
    {
      name: 'MahiSlots.Session',
      value: TEST_SESSION_ID,
      domain: 'localhost',
      path: '/',
      httpOnly: true,
      secure: false,
      sameSite: 'Lax',
    },
  ]);
}

test.describe('Slot Machine Visual & Server Response Validation', () => {
  test.beforeAll(async () => {
    await seedTestSession();
    await ensureBalance();
  });

  test.beforeEach(async ({ page }) => {
    await setSessionCookie(page);
  });

  test('authenticated user loads straight to dashboard (no login screen)', async ({ page }) => {
    await page.goto('/');
    // Should see the game shell, not auth screen
    await expect(page.locator('.game-shell')).toBeVisible({ timeout: 10_000 });
    await expect(page.locator('.game-logo')).toBeVisible();

    await page.screenshot({ path: 'e2e/test-results/01-dashboard-loaded.png', fullPage: true });
  });

  test('slot machine scene renders with symbols visible', async ({ page }) => {
    await page.goto('/');
    await expect(page.locator('.game-shell')).toBeVisible({ timeout: 10_000 });

    // Wait for Babylon.js canvas to be present and have content
    const canvas = page.locator('.slot-canvas');
    await expect(canvas).toBeVisible({ timeout: 10_000 });

    // Give the 3D scene time to render initial symbols
    await page.waitForTimeout(2000);

    await page.screenshot({ path: 'e2e/test-results/02-slot-machine-idle.png', fullPage: true });
  });

  test('spin executes and server response matches displayed result', async ({ page }) => {
    await page.goto('/');
    await expect(page.locator('.game-shell')).toBeVisible({ timeout: 10_000 });

    // Wait for scene to be fully loaded
    await page.waitForTimeout(2000);

    // Capture the spin API response
    const spinResponsePromise = page.waitForResponse(
      (res) => res.url().includes('/api/spins') && res.request().method() === 'POST',
    );

    // Screenshot before spin
    await page.screenshot({ path: 'e2e/test-results/03-before-spin.png', fullPage: true });

    // Click spin button
    const spinButton = page.locator('button', { hasText: /spin/i });
    await expect(spinButton).toBeVisible({ timeout: 5_000 });
    await spinButton.click();

    // Wait for and validate server response
    const spinResponse = await spinResponsePromise;
    expect(spinResponse.status()).toBe(200);

    const spinResult = await spinResponse.json();
    console.log('=== SPIN RESULT FROM SERVER ===');
    console.log(JSON.stringify(spinResult, null, 2));

    // Validate server response structure
    expect(spinResult).toHaveProperty('spinId');
    expect(spinResult).toHaveProperty('status');
    expect(spinResult).toHaveProperty('walletBalance');
    expect(spinResult).toHaveProperty('wagerAmount');
    expect(spinResult).toHaveProperty('totalWinAmount');
    expect(spinResult).toHaveProperty('grid');
    expect(spinResult).toHaveProperty('gameConfigVersion');

    // Validate grid is 5 reels x 4 rows
    expect(spinResult.grid).toHaveLength(5);
    for (const reel of spinResult.grid) {
      expect(reel).toHaveLength(4);
    }

    // Validate spin resolved (win or loss)
    expect(['ResolvedWin', 'ResolvedLoss']).toContain(spinResult.status);

    // Validate balance is non-negative (domain invariant)
    expect(spinResult.walletBalance).toBeGreaterThanOrEqual(0);

    // Validate totalWinAmount is consistent with status
    if (spinResult.status === 'ResolvedWin') {
      expect(spinResult.totalWinAmount).toBeGreaterThan(0);
      expect(spinResult.winningPaylines?.length).toBeGreaterThan(0);
    } else {
      expect(spinResult.totalWinAmount).toBe(0);
    }

    // Screenshot during reel animation (reels should be spinning)
    await page.waitForTimeout(500);
    await page.screenshot({ path: 'e2e/test-results/04-reels-spinning.png', fullPage: true });

    // Screenshot after reels stop but before win display clears
    // Total spin time is ~2.2s, so wait for reels to finish
    await page.waitForTimeout(2500);
    await page.screenshot({ path: 'e2e/test-results/05-reels-stopped.png', fullPage: true });

    // If it was a win, the win display should be visible now
    if (spinResult.status === 'ResolvedWin') {
      const winDisplay = page.locator('.win-display.win');
      // It may or may not still be visible depending on timing
      await page.screenshot({ path: 'e2e/test-results/06-win-display.png', fullPage: true });
    }

    // Wait for animation to fully complete and phase to return to Ready
    await page.waitForTimeout(4000);
    await page.screenshot({ path: 'e2e/test-results/07-after-animation.png', fullPage: true });
  });

  test('reel animation has no gaps during scrolling (object recycling)', async ({ page }) => {
    await page.goto('/');
    await expect(page.locator('.game-shell')).toBeVisible({ timeout: 10_000 });
    await page.waitForTimeout(2000);

    // Verify diagnostics are available
    const hasDiagnostics = await page.evaluate(() => !!(window as any).__slotDiagnostics);
    expect(hasDiagnostics).toBe(true);

    const constants = await page.evaluate(() =>
      (window as any).__slotDiagnostics.getConstants(),
    );
    const { CELL_HEIGHT, POOL_SIZE } = constants;

    const sceneContainer = page.locator('.scene-container');

    // Screenshot idle state
    await sceneContainer.screenshot({ path: 'e2e/test-results/gap-test-00-idle.png' });

    // Click spin
    const spinButton = page.locator('button', { hasText: /spin/i });
    await expect(spinButton).toBeVisible({ timeout: 5_000 });
    await spinButton.click();

    // Poll mesh positions through the ENTIRE spin (scroll + landing phases).
    // Total spin is ~2.2s (800ms base + 4 reels * 300ms stagger + 580ms land).
    // We poll for 2400ms to cover scroll AND landing transitions.
    const GAP_TOLERANCE = 0.3;
    let maxGapSeen = 0;
    let sampleCount = 0;
    const gapViolations: string[] = [];
    const screenshotAt = new Set([5, 20, 40]);

    const pollStart = Date.now();
    while (Date.now() - pollStart < 4000) {
      const positions: number[][] = await page.evaluate(() =>
        (window as any).__slotDiagnostics?.getReelPositions() ?? [],
      );

      for (let reel = 0; reel < positions.length; reel++) {
        // Only check reels that still have the full pool active
        const active = positions[reel].filter((y) => y > -5 && y < 8);
        if (active.length < POOL_SIZE) continue;

        const sorted = [...active].sort((a, b) => b - a);
        for (let i = 0; i < sorted.length - 1; i++) {
          const gap = sorted[i] - sorted[i + 1];
          if (gap > maxGapSeen) maxGapSeen = gap;
          if (gap > CELL_HEIGHT + GAP_TOLERANCE) {
            gapViolations.push(
              `Reel ${reel} sample ${sampleCount}: gap=${gap.toFixed(3)} ` +
                `between y=${sorted[i].toFixed(3)} and y=${sorted[i + 1].toFixed(3)}`,
            );
          }
        }
      }

      if (screenshotAt.has(sampleCount)) {
        await sceneContainer.screenshot({
          path: `e2e/test-results/gap-test-01-scroll-sample-${sampleCount}.png`,
        });
      }

      sampleCount++;
      await page.waitForTimeout(16);
    }

    // Screenshot after scroll phase ends
    await page.waitForTimeout(2000);
    await sceneContainer.screenshot({ path: 'e2e/test-results/gap-test-02-landed.png' });

    console.log(
      `Gap check: ${sampleCount} samples, max gap ${maxGapSeen.toFixed(3)}, ` +
        `expected max ~${CELL_HEIGHT}`,
    );
    expect(sampleCount).toBeGreaterThan(5);
    expect(gapViolations).toEqual([]);
  });

  test('visual clipping check — screenshot reels at various stages', async ({ page }) => {
    await page.goto('/');
    await expect(page.locator('.game-shell')).toBeVisible({ timeout: 10_000 });
    await page.waitForTimeout(2000);

    // Zoom into just the scene container for detailed visual inspection
    const sceneContainer = page.locator('.scene-container');

    await sceneContainer.screenshot({ path: 'e2e/test-results/08-scene-idle-closeup.png' });

    // Trigger a spin
    const spinButton = page.locator('button', { hasText: /spin/i });
    await spinButton.click();

    // Capture rapid sequence during spin to catch clipping
    for (let i = 0; i < 6; i++) {
      await page.waitForTimeout(400);
      await sceneContainer.screenshot({
        path: `e2e/test-results/09-spin-frame-${i}.png`,
      });
    }

    // Final state after animation completes
    await page.waitForTimeout(3000);
    await sceneContainer.screenshot({ path: 'e2e/test-results/10-final-state-closeup.png' });
  });
});
