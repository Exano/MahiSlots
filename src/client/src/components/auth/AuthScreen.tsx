import { useCallback } from 'react';
import { useGame } from '../../state/GameContext';
import { exchangeGoogleAuth, getCurrentUser } from '../../api/client';
import './AuthScreen.css';

declare global {
  interface Window {
    google?: {
      accounts: {
        id: {
          initialize: (config: Record<string, unknown>) => void;
          renderButton: (element: HTMLElement, config: Record<string, unknown>) => void;
        };
      };
    };
  }
}

export function AuthScreen() {
  const { state, dispatch } = useGame();

  const handleGoogleCallback = useCallback(
    async (response: { credential: string }) => {
      dispatch({ type: 'AUTH_START' });
      try {
        await exchangeGoogleAuth(response.credential);
        const user = await getCurrentUser();
        dispatch({
          type: 'AUTH_SUCCESS',
          userId: user.userId,
          displayName: user.displayName,
          role: user.role,
          walletBalance: user.walletBalance,
          canTopOff: user.canTopOff,
        });
      } catch {
        dispatch({ type: 'AUTH_FAIL', error: 'Authentication failed. Please try again.' });
      }
    },
    [dispatch],
  );

  const googleButtonRef = useCallback(
    (node: HTMLDivElement | null) => {
      if (!node || !window.google) return;
      window.google.accounts.id.initialize({
        client_id: import.meta.env.VITE_GOOGLE_CLIENT_ID ?? '',
        callback: handleGoogleCallback,
      });
      window.google.accounts.id.renderButton(node, {
        theme: 'filled_black',
        size: 'large',
        shape: 'pill',
        text: 'signin_with',
        width: 300,
      });
    },
    [handleGoogleCallback],
  );

  return (
    <div className="auth-screen">
      <div className="auth-card">
        <h1 className="auth-title">
          <span className="title-mahi">Mahi</span>
          <span className="title-slots">Slots</span>
        </h1>
        <p className="auth-subtitle">Premium 3D Slot Machine Experience</p>

        {state.phase === 'Authenticating' ? (
          <div className="auth-loading">Signing in...</div>
        ) : (
          <div ref={googleButtonRef} className="google-btn-container" />
        )}

        {state.error && <p className="auth-error">{state.error}</p>}

        <p className="auth-disclaimer">
          Demo platform — no real money. Play credits only.
        </p>
      </div>
    </div>
  );
}
