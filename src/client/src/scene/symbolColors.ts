import type { SymbolType } from '../types/api';

export const SYMBOL_COLORS: Record<SymbolType, [number, number, number]> = {
  J: [0.2, 0.5, 1.0],       // Blue
  Q: [0.8, 0.2, 0.8],       // Purple
  K: [0.2, 0.8, 0.2],       // Green
  A: [1.0, 0.3, 0.3],       // Red
  Premium1: [1.0, 0.84, 0], // Gold
  Premium2: [0, 1.0, 0.84], // Cyan
  Premium3: [1.0, 0.5, 0],  // Orange
  Premium4: [0.8, 0, 0.4],  // Magenta
  Wild: [1.0, 1.0, 1.0],    // White (glow)
  Scatter: [1.0, 0, 1.0],   // Hot pink
};

export const SYMBOL_LABELS: Record<SymbolType, string> = {
  J: 'J',
  Q: 'Q',
  K: 'K',
  A: 'A',
  Premium1: 'P1',
  Premium2: 'P2',
  Premium3: 'P3',
  Premium4: 'P4',
  Wild: 'W',
  Scatter: 'SC',
};
