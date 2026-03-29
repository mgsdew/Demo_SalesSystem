import { useState } from 'react';
import { paymentService } from '../services/api';

function CardValidator() {
  const [cardNumber, setCardNumber] = useState('');
  const [validationResult, setValidationResult] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const handleValidateCard = async (e) => {
    e.preventDefault();
    setLoading(true);
    setError('');
    setValidationResult(null);

    try {
      const response = await paymentService.validateCard(cardNumber);
      setValidationResult(response.data);
      setCardNumber('');
    } catch (err) {
      setError(err.response?.data?.detail || 'Card validation failed. Please try again.');
    } finally {
      setLoading(false);
    }
  };

  const testCards = [
    { type: 'Visa', number: '4532015112830366' },
    { type: 'MasterCard', number: '5425233430109903' },
    { type: 'Amex', number: '374245455400126' },
    { type: 'Discover', number: '6011000991300009' },
  ];

  return (
    <div>
      <h1 className="text-4xl font-bold mb-2">Credit Card Validator</h1>
      <p className="text-base-content mb-8">
        Validate credit card numbers using the Luhn algorithm
      </p>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-8">
        <div className="card bg-base-100 shadow-xl">
          <div className="card-body">
            <h2 className="card-title">
              <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M3 10h18M7 15h1m4 0h1m-7 4h12a3 3 0 003-3V8a3 3 0 00-3-3H6a3 3 0 00-3 3v8a3 3 0 003 3z" /></svg>
              Validate Card Number
            </h2>

            {error && (
              <div className="alert alert-error shadow-lg my-4">
                <div>
                  <svg xmlns="http://www.w3.org/2000/svg" className="stroke-current flex-shrink-0 h-6 w-6" fill="none" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M10 14l2-2m0 0l2-2m-2 2l-2-2m2 2l2 2m7-2a9 9 0 11-18 0 9 9 0 0118 0z" /></svg>
                  <span>{error}</span>
                </div>
              </div>
            )}

            <form onSubmit={handleValidateCard}>
              <div className="form-control">
                <label className="label">
                  <span className="label-text">Card Number</span>
                </label>
                <input
                  type="text"
                  placeholder="Enter card number"
                  className="input input-bordered"
                  value={cardNumber}
                  onChange={(e) => setCardNumber(e.target.value.replace(/\D/g, ''))}
                  required
                  disabled={loading}
                  maxLength={16}
                />
              </div>
              <div className="form-control mt-6">
                <button type="submit" className="btn btn-primary" disabled={loading}>
                  {loading ? <span className="loading loading-spinner"></span> : 'Validate Card'}
                </button>
              </div>
            </form>

            {validationResult && (
              <div className={`mt-4 p-4 rounded-lg ${validationResult.isValid ? 'bg-success text-success-content' : 'bg-error text-error-content'}`}>
                <h3 className="font-bold text-lg">{validationResult.isValid ? 'Card is Valid' : 'Card is Invalid'}</h3>
                <p>Card Type: {validationResult.cardType}</p>
              </div>
            )}
          </div>
        </div>

        <div className="card bg-base-100 shadow-xl">
          <div className="card-body">
            <h2 className="card-title">Test Card Numbers</h2>
            <div className="space-y-2">
              {testCards.map((card) => (
                <div key={card.type} className="flex items-center justify-between p-2 bg-base-200 rounded-lg">
                  <span className="font-semibold">{card.type}</span>
                  <div className="flex items-center">
                    <span className="mr-2">{card.number}</span>
                    <button className="btn btn-xs btn-ghost" onClick={() => setCardNumber(card.number)}>
                      Copy
                    </button>
                  </div>
                </div>
              ))}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}

export default CardValidator;

