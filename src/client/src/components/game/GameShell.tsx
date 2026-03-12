import { useEffect } from 'react';
import { useGame } from '../../state/GameContext';
import { WalletDisplay } from '../wallet/WalletDisplay';
import { SpinControls } from './SpinControls';
import { WinDisplay } from './WinDisplay';
import { SpinHistory } from '../wallet/SpinHistory';
import { LedgerHistory } from '../wallet/LedgerHistory';
import { JackpotTicker } from '../shared/JackpotTicker';
import { AdminPanel } from '../admin/AdminPanel';
import { SlotScene } from '../../scene/SlotScene';
import './GameShell.css';

export function GameShell() {
  const { state, dispatch } = useGame();

  // Listen for 401 events from API client
  useEffect(() => {
    const handler = () => dispatch({ type: 'LOGOUT' });
    window.addEventListener('mahislots:unauthenticated', handler);
    return () => window.removeEventListener('mahislots:unauthenticated', handler);
  }, [dispatch]);

  return (
    <div className="game-shell">
      <header className="game-header">
        <div className="header-left">
          <h1 className="game-logo">
            <span className="logo-mahi">Mahi</span>
            <span className="logo-slots">Slots</span>
          </h1>
        </div>
        <JackpotTicker />
        <div className="header-right">
          <WalletDisplay />
          <span className="user-name">{state.displayName}</span>
        </div>
      </header>

      <main className="game-main">
        <div className="scene-container">
          <SlotScene />
          <WinDisplay />
        </div>
        <SpinControls />
      </main>

      <aside className="game-sidebar">
        <SpinHistory />
        <LedgerHistory />
        {state.role === 'Admin' && <AdminPanel />}
      </aside>
    </div>
  );
}
