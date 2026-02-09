import { useState } from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import { ThemeProvider } from '@mui/material/styles';
import CssBaseline from '@mui/material/CssBaseline';
import theme from './theme';
import Login from './components/Login';
import Registration from './components/Registration';
import DashboardLayout from './components/DashboardLayout';
import Home from './components/Home';
import CardValidator from './components/CardValidator';
import UserManagement from './components/UserManagement';
import HealthMonitor from './components/HealthMonitor';
import SessionManager from './components/SessionManager';

function App() {
  const [token, setToken] = useState(localStorage.getItem('token'));
  const [user, setUser] = useState(JSON.parse(localStorage.getItem('user') || 'null'));
  const [sessionWarning, setSessionWarning] = useState(null);

  const handleLogin = (authToken, userData) => {
    setToken(authToken);
    setUser(userData);
    localStorage.setItem('token', authToken);
    localStorage.setItem('user', JSON.stringify(userData));
    setSessionWarning(null);
  };

  const handleLogout = () => {
    setToken(null);
    setUser(null);
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    setSessionWarning(null);
  };

  const handleSessionExpiry = () => {
    handleLogout();
    alert('Your session has expired. Please login again.');
  };

  const handleExtendSession = (newToken) => {
    setToken(newToken);
    localStorage.setItem('token', newToken);
    setSessionWarning(null);
  };

  const isAdmin = user?.role?.toLowerCase() === 'admin';

  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <Router>
        <SessionManager
          token={token}
          onSessionWarning={setSessionWarning}
          onSessionExpiry={handleSessionExpiry}
          onSessionExtended={handleExtendSession}
        />
        <Routes>
          <Route
            path="/login"
            element={!token ? <Login onLogin={handleLogin} /> : <Navigate to="/dashboard" />}
          />
          <Route
            path="/register"
            element={!token ? <Registration /> : <Navigate to="/dashboard" />}
          />
          <Route
            path="/dashboard"
            element={
              token ? (
                <DashboardLayout user={user} onLogout={handleLogout} sessionWarning={sessionWarning} />
              ) : (
                <Navigate to="/login" />
              )
            }
          >
            <Route index element={<Home user={user} />} />
            <Route path="card-validator" element={<CardValidator />} />
            <Route
              path="users"
              element={isAdmin ? <UserManagement /> : <Navigate to="/dashboard" />}
            />
            <Route
              path="health"
              element={isAdmin ? <HealthMonitor /> : <Navigate to="/dashboard" />}
            />
          </Route>
          <Route path="/" element={<Navigate to={token ? '/dashboard' : '/login'} />} />
          <Route path="*" element={<Navigate to={token ? '/dashboard' : '/login'} />} />
        </Routes>
      </Router>
    </ThemeProvider>
  );
}

export default App;
