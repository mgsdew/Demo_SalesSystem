import { useEffect, useRef } from 'react';
import { userService } from '../services/api';

function SessionManager({ token, onSessionWarning, onSessionExpiry, onSessionExtended }) {
  const intervalRef = useRef(null);
  const warningShownRef = useRef(false);

  useEffect(() => {
    if (token) {
      // Check session every 30 seconds
      intervalRef.current = setInterval(checkSession, 30000);
      // Initial check
      checkSession();
    } else {
      if (intervalRef.current) {
        clearInterval(intervalRef.current);
        intervalRef.current = null;
      }
      onSessionWarning(null);
      warningShownRef.current = false;
    }

    return () => {
      if (intervalRef.current) {
        clearInterval(intervalRef.current);
      }
    };
  }, [token]);

  const checkSession = async () => {
    if (!token) return;

    try {
      const response = await userService.validateToken();
      const { isValid, minutesUntilExpiry, isExpiringSoon, canExtend } = response.data;

      if (!isValid) {
        onSessionExpiry();
        return;
      }

      if (isExpiringSoon && !warningShownRef.current) {
        onSessionWarning({
          minutesLeft: minutesUntilExpiry,
          canExtend,
          extendSession: () => extendSession(),
        });
        warningShownRef.current = true;
      } else if (!isExpiringSoon && warningShownRef.current) {
        onSessionWarning(null);
        warningShownRef.current = false;
      }
    } catch (error) {
      console.error('Session validation failed:', error);
      // If validation fails, assume session is invalid
      onSessionExpiry();
    }
  };

  const extendSession = async () => {
    try {
      const response = await userService.extendToken();

      if (response.data.success) {
        onSessionExtended(response.data.newToken);
        onSessionWarning(null);
        warningShownRef.current = false;
        alert('Session extended successfully!');
      } else {
        alert('Failed to extend session: ' + response.data.message);
      }
    } catch (error) {
      console.error('Session extension failed:', error);
      alert('Failed to extend session. Please try again.');
    }
  };

  return null; // This component doesn't render anything
}

export default SessionManager;



