import { useState } from 'react';
import {
  Container,
  Grid,
  Card,
  CardContent,
  Typography,
  TextField,
  Button,
  Box,
  Alert,
  CircularProgress,
  Chip,
  Paper,
} from '@mui/material';
import { CreditCard, CheckCircle, Cancel } from '@mui/icons-material';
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
    <Container maxWidth="lg">
      <Typography variant="h4" gutterBottom fontWeight="bold">
        Credit Card Validator
      </Typography>
      <Typography variant="body1" color="text.secondary" paragraph>
        Validate credit card numbers using the Luhn algorithm
      </Typography>

      <Grid container spacing={3}>
        <Grid item xs={12} md={6}>
          <Card>
            <CardContent>
              <Typography variant="h6" gutterBottom>
                <CreditCard sx={{ verticalAlign: 'middle', mr: 1 }} />
                Validate Card Number
              </Typography>

              {error && (
                <Alert severity="error" sx={{ mb: 2 }}>
                  {error}
                </Alert>
              )}

              <form onSubmit={handleValidateCard}>
                <TextField
                  fullWidth
                  label="Card Number"
                  value={cardNumber}
                  onChange={(e) => setCardNumber(e.target.value.replace(/\D/g, ''))}
                  placeholder="Enter card number"
                  required
                  disabled={loading}
                  inputProps={{ maxLength: 16 }}
                  margin="normal"
                />
                <Button
                  type="submit"
                  fullWidth
                  variant="contained"
                  size="large"
                  disabled={loading}
                  sx={{ mt: 2 }}
                >
                  {loading ? <CircularProgress size={24} /> : 'Validate Card'}
                </Button>
              </form>

              {validationResult && (
                <Paper
                  elevation={0}
                  sx={{
                    mt: 3,
                    p: 2,
                    bgcolor: validationResult.isValid ? 'success.light' : 'error.light',
                    color: validationResult.isValid ? 'success.dark' : 'error.dark',
                  }}
                >
                  <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
                    {validationResult.isValid ? (
                      <CheckCircle sx={{ mr: 1 }} />
                    ) : (
                      <Cancel sx={{ mr: 1 }} />
                    )}
                    <Typography variant="h6">
                      {validationResult.isValid ? 'Valid Card' : 'Invalid Card'}
                    </Typography>
                  </Box>
                  <Typography variant="body2" gutterBottom>
                    <strong>Card Number:</strong> {validationResult.maskedCardNumber}
                  </Typography>
                  <Typography variant="body2" gutterBottom>
                    <strong>Card Type:</strong> {validationResult.cardType}
                  </Typography>
                  {validationResult.message && (
                    <Typography variant="body2" gutterBottom>
                      <strong>Message:</strong> {validationResult.message}
                    </Typography>
                  )}
                </Paper>
              )}
            </CardContent>
          </Card>
        </Grid>

        <Grid item xs={12} md={6}>
          <Card>
            <CardContent>
              <Typography variant="h6" gutterBottom>
                Test Card Numbers
              </Typography>
              <Typography variant="body2" color="text.secondary" paragraph>
                Use these test card numbers to validate the system
              </Typography>
              {testCards.map((card) => (
                <Paper
                  key={card.number}
                  elevation={0}
                  sx={{
                    p: 2,
                    mb: 2,
                    bgcolor: 'grey.50',
                    cursor: 'pointer',
                    '&:hover': { bgcolor: 'grey.100' },
                  }}
                  onClick={() => setCardNumber(card.number)}
                >
                  <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                    <Box>
                      <Typography variant="subtitle2" fontWeight="bold">
                        {card.type}
                      </Typography>
                      <Typography variant="body2" color="text.secondary">
                        {card.number}
                      </Typography>
                    </Box>
                    <Chip label="Copy" size="small" />
                  </Box>
                </Paper>
              ))}
            </CardContent>
          </Card>
        </Grid>
      </Grid>
    </Container>
  );
}

export default CardValidator;
