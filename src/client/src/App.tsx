import { useEffect } from 'react';
import { GameProvider, useGame } from './state/GameContext';
import { getCurrentUser } from './api/client';
import { AuthScreen } from './components/auth/AuthScreen';
import { GameShell } from './components/game/GameShell';

function AppContent() {
  const { state, dispatch } = useGame();

  // Restore session on app load — if a valid cookie exists, skip straight to dashboard
  useEffect(() => {
    let mounted = true;

    const restore = async () => {
      dispatch({ type: 'AUTH_START' });
      try {
        const user = await getCurrentUser();
        if (mounted) {
          dispatch({
            type: 'AUTH_SUCCESS',
            userId: user.userId,
            displayName: user.displayName,
            role: user.role,
            walletBalance: user.walletBalance,
            canTopOff: user.canTopOff,
          });
        }
      } catch {
        if (mounted) {
          dispatch({ type: 'LOGOUT' });
        }
      }
    };

    restore();
    return () => { mounted = false; };
  }, [dispatch]);

  if (state.phase === 'Unauthenticated') {
    return <AuthScreen />;
  }

  if (state.phase === 'Authenticating') {
    return null;
  }

  return <GameShell />;
}

export default function App() {
  return (
    <GameProvider>
      <AppContent />
    </GameProvider>
  );
}
