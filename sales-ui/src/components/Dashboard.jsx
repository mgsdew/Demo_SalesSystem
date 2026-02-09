import { useState } from 'react'
import axios from 'axios'
import './Dashboard.css'

function Dashboard({ user, token, onLogout, sessionWarning, onExtendSession }) {
  const [cardNumber, setCardNumber] = useState('')
  const [validationResult, setValidationResult] = useState(null)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  const handleValidateCard = async (e) => {
    e.preventDefault()
    setLoading(true)
    setError('')
    setValidationResult(null)

    try {
      const response = await axios.post(
        'http://localhost:5159/api/CardPayment/validate',
        { cardNumber },
        {
          headers: {
            'Authorization': `Bearer ${token}`,
            'Content-Type': 'application/json'
          }
        }
      )

      setValidationResult(response.data)
      setCardNumber('')
    } catch (err) {
      setError(err.response?.data?.detail || 'Card validation failed. Please try again.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="dashboard-container">
      <header className="dashboard-header">
        <h1>Sales System Dashboard</h1>
        <div className="user-info">
          <span>Welcome, {user?.username}</span>
          <span className="user-role">{user?.role}</span>
          <button onClick={onLogout} className="logout-button">Logout</button>
        </div>
      </header>

      {sessionWarning && (
        <div className="session-warning">
          <div className="warning-content">
            <span className="warning-icon">⚠️</span>
            <span className="warning-text">
              Your session expires in {sessionWarning.minutesLeft} minute{sessionWarning.minutesLeft !== 1 ? 's' : ''}.
            </span>
            {sessionWarning.canExtend && (
              <button
                onClick={sessionWarning.extendSession}
                className="extend-button"
              >
                Extend Session
              </button>
            )}
          </div>
        </div>
      )}

      <div className="dashboard-content">
        <div className="card-validator-section">
          <h2>Credit Card Validator</h2>
          
          {error && <div className="error-message">{error}</div>}
          
          <form onSubmit={handleValidateCard} className="validator-form">
            <div className="form-group">
              <label htmlFor="cardNumber">Card Number</label>
              <input
                id="cardNumber"
                type="text"
                value={cardNumber}
                onChange={(e) => setCardNumber(e.target.value.replace(/\D/g, ''))}
                placeholder="Enter card number"
                required
                disabled={loading}
                maxLength="16"
              />
            </div>
            <button type="submit" disabled={loading} className="validate-button">
              {loading ? 'Validating...' : 'Validate Card'}
            </button>
          </form>

          {validationResult && (
            <div className={`result-card ${validationResult.isValid ? 'valid' : 'invalid'}`}>
              <h3>{validationResult.isValid ? '✓ Valid Card' : '✗ Invalid Card'}</h3>
              <div className="result-details">
                <p><strong>Card Number:</strong> {validationResult.maskedCardNumber}</p>
                <p><strong>Card Type:</strong> {validationResult.cardType}</p>
                <p><strong>Status:</strong> {validationResult.isValid ? 'Valid' : 'Invalid'}</p>
                {validationResult.message && (
                  <p><strong>Message:</strong> {validationResult.message}</p>
                )}
              </div>
            </div>
          )}
        </div>

        <div className="info-section">
          <h3>Test Card Numbers</h3>
          <ul>
            <li><strong>Visa:</strong> 4532015112830366</li>
            <li><strong>MasterCard:</strong> 5425233430109903</li>
            <li><strong>Amex:</strong> 374245455400126</li>
            <li><strong>Discover:</strong> 6011000991300009</li>
          </ul>
        </div>
      </div>
    </div>
  )
}

export default Dashboard
