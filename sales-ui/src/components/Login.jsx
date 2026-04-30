import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { userService } from '../services/api';

function Login({ onLogin }) {
  const [usernameOrEmail, setUsernameOrEmail] = useState('');
  const [password, setPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const navigate = useNavigate();

  const normalizeUsernameOrEmail = (value) => {
    const normalized = value.trim();
    return normalized.includes('@') ? normalized.toLowerCase() : normalized;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    const normalizedUsernameOrEmail = normalizeUsernameOrEmail(usernameOrEmail);

    if (!normalizedUsernameOrEmail || !password) {
      setError('Username/email and password are required.');
      return;
    }

    setLoading(true);
    setError('');

    try {
      const response = await userService.authenticate(normalizedUsernameOrEmail, password);
      console.log('Login response:', response.data);
      const { token, user } = response.data;
      onLogin(token, user);
      navigate('/dashboard');
    } catch (err) {
      const apiError = err.response?.data?.error;
      const validationErrors = err.response?.data?.errors;

      if (apiError) {
        setError(apiError);
      } else if (validationErrors) {
        const messages = Object.values(validationErrors).flat();
        setError(messages.join(' '));
      } else {
        setError('Authentication failed. Please check your credentials.');
      }
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen flex items-center justify-center bg-base-200">
      <div className="card w-full max-w-sm shadow-2xl bg-base-100">
        <div className="card-body">
          <div className="text-center mb-4">
            <h1 className="text-3xl font-bold text-primary">Sales System</h1>
            <p className="text-base-content">Sign in to your account</p>
          </div>

          {error && (
            <div className="alert alert-error shadow-lg mb-4">
              <div>
                <svg xmlns="http://www.w3.org/2000/svg" className="stroke-current flex-shrink-0 h-6 w-6" fill="none" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M10 14l2-2m0 0l2-2m-2 2l-2-2m2 2l2 2m7-2a9 9 0 11-18 0 9 9 0 0118 0z" /></svg>
                <span>{error}</span>
              </div>
            </div>
          )}

          <form onSubmit={handleSubmit}>
            <div className="form-control">
              <input
                type="text"
                placeholder="Username or Email"
                className="input input-bordered"
                value={usernameOrEmail}
                onChange={(e) => setUsernameOrEmail(e.target.value)}
                onBlur={(e) => setUsernameOrEmail(normalizeUsernameOrEmail(e.target.value))}
                required
                disabled={loading}
                autoComplete="username"
                autoFocus
              />
            </div>

            <div className="form-control pt-4 relative">
              <div className="relative">
                <input
                  type={showPassword ? 'text' : 'password'}
                  placeholder="Password"
                  className="input input-bordered w-full"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  required
                  disabled={loading}
                  autoComplete="current-password"
                />
                <button
                  type="button"
                  className="absolute top-1/2 right-3 -translate-y-1/2"
                  onClick={() => setShowPassword(!showPassword)}
                >
                  {showPassword ? (
                    <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" /><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" /></svg>
                  ) : (
                    <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M13.875 18.825A10.05 10.05 0 0112 19c-4.478 0-8.268-2.943-9.542-7 1.274-4.057 5.064-7 9.542-7 1.426 0 2.79.366 4 .994M18 9.4C19.06 10.194 20 11.333 20 12c-1.274 4.057-5.064 7-9.542 7a10.02 10.02 0 01-2.092-.25" /><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M1 1l22 22" /></svg>
                  )}
                </button>
              </div>
            </div>

            <div className="form-control mt-6">
              <button type="submit" className="btn btn-primary" disabled={loading}>
                {loading ? <span className="loading loading-spinner"></span> : 'Login'}
              </button>
            </div>
          </form>

          {/* <Link to="/register" className="btn btn-outline btn-primary w-full">
            Create a new account
          </Link> */}
        </div>
      </div>
    </div>
  );
}

export default Login;

