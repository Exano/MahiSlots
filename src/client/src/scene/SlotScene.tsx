import { useEffect, useRef, useCallback, useState } from 'react';
import { useGame } from '../state/GameContext';
import type { SlotMachineAPI } from './slotMachine';
import './SlotScene.css';

export function SlotScene() {
  const canvasRef = useRef<HTMLCanvasElement>(null);
  const apiRef = useRef<SlotMachineAPI | null>(null);
  const { state, dispatch } = useGame();
  const [loading, setLoading] = useState(true);

  // Lazy-load Babylon.js and initialize scene
  useEffect(() => {
    const canvas = canvasRef.current;
    if (!canvas) return;

    let disposed = false;

    import('./slotMachine').then(({ createSlotMachineScene }) => {
      if (disposed) return;
      const api = createSlotMachineScene(canvas);
      apiRef.current = api;
      // Expose diagnostics for E2E testing
      (window as any).__slotDiagnostics = {
        getReelPositions: api.getReelPositions,
        getConstants: api.getConstants,
      };
      setLoading(false);
    }).catch((err) => {
      console.error('Failed to initialize 3D scene:', err);
      setLoading(false);
    });

    return () => {
      disposed = true;
      apiRef.current?.dispose();
      apiRef.current = null;
      delete (window as any).__slotDiagnostics;
    };
  }, []);

  // Trigger reel animation on spin result
  useEffect(() => {
    if (state.phase === 'AnimatingResult' && state.lastSpinResult?.grid && apiRef.current) {
      apiRef.current.spinReels(
        state.lastSpinResult.grid,
        state.lastSpinResult.winningPaylines ?? [],
        () => dispatch({ type: 'REELS_STOPPED' }),
      );
    }
  }, [state.phase, state.lastSpinResult, dispatch]);

  // Handle canvas resize
  const handleResize = useCallback(() => {
    apiRef.current?.resize();
  }, []);

  useEffect(() => {
    window.addEventListener('resize', handleResize);
    return () => window.removeEventListener('resize', handleResize);
  }, [handleResize]);

  return (
    <div className="slot-scene">
      {loading && <div className="scene-loading">Loading 3D Scene...</div>}
      <canvas ref={canvasRef} className="slot-canvas" />
    </div>
  );
}
