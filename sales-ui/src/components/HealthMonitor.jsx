import { useState, useEffect } from 'react';
import {
  Container,
  Typography,
  Grid,
  Card,
  CardContent,
  Box,
  Chip,
  CircularProgress,
  Alert,
  IconButton,
  List,
  ListItem,
  ListItemText,
} from '@mui/material';
import {
  CheckCircle,
  Error,
  Warning,
  Refresh,
  Storage,
  Cloud,
  Memory,
} from '@mui/icons-material';
import { healthService } from '../services/api';

function HealthMonitor() {
  const [healthData, setHealthData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [lastUpdate, setLastUpdate] = useState(null);

  const fetchHealth = async () => {
    setLoading(true);
    setError('');
    try {
      const data = await healthService.getAllHealth();
      setHealthData(data);
      setLastUpdate(new Date());
    } catch (err) {
      setError('Failed to fetch health data');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchHealth();
    const interval = setInterval(fetchHealth, 30000); // Refresh every 30 seconds
    return () => clearInterval(interval);
  }, []);

  const getStatusIcon = (status) => {
    switch (status?.toLowerCase()) {
      case 'healthy':
        return <CheckCircle color="success" />;
      case 'degraded':
        return <Warning color="warning" />;
      case 'unhealthy':
        return <Error color="error" />;
      default:
        return <Error color="error" />;
    }
  };

  const getStatusColor = (status) => {
    switch (status?.toLowerCase()) {
      case 'healthy':
        return 'success';
      case 'degraded':
        return 'warning';
      case 'unhealthy':
        return 'error';
      default:
        return 'error';
    }
  };

  const renderApiHealth = (apiName, apiData) => {
    if (!apiData || apiData.status === 'error') {
      return (
        <Card>
          <CardContent>
            <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
              <Error color="error" sx={{ mr: 1 }} />
              <Typography variant="h6">{apiName}</Typography>
              <Chip label="Offline" color="error" size="small" sx={{ ml: 'auto' }} />
            </Box>
            <Alert severity="error">
              {apiData?.error || 'Service is unavailable'}
            </Alert>
          </CardContent>
        </Card>
      );
    }

    const healthInfo = apiData.data;
    const overallStatus = healthInfo?.status || 'Unhealthy';

    return (
      <Card>
        <CardContent>
          <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
            {getStatusIcon(overallStatus)}
            <Typography variant="h6" sx={{ ml: 1 }}>
              {apiName}
            </Typography>
            <Chip
              label={overallStatus}
              color={getStatusColor(overallStatus)}
              size="small"
              sx={{ ml: 'auto' }}
            />
          </Box>

          {healthInfo?.entries && (
            <List dense>
              {Object.entries(healthInfo.entries).map(([key, value]) => (
                <ListItem key={key} divider>
                  <Box sx={{ display: 'flex', alignItems: 'center', width: '100%' }}>
                    {key.toLowerCase().includes('sql') && <Storage sx={{ mr: 1 }} />}
                    {key.toLowerCase().includes('rabbit') && <Cloud sx={{ mr: 1 }} />}
                    {key.toLowerCase().includes('redis') && <Memory sx={{ mr: 1 }} />}
                    <ListItemText
                      primary={key}
                      secondary={value.description || 'No description'}
                    />
                    <Chip
                      label={value.status}
                      color={getStatusColor(value.status)}
                      size="small"
                    />
                  </Box>
                </ListItem>
              ))}
            </List>
          )}

          {healthInfo?.totalDuration && (
            <Typography variant="caption" color="text.secondary" sx={{ mt: 2, display: 'block' }}>
              Response Time: {healthInfo.totalDuration}
            </Typography>
          )}
        </CardContent>
      </Card>
    );
  };

  return (
    <Container maxWidth="lg">
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
        <div>
          <Typography variant="h4" gutterBottom fontWeight="bold">
            System Health Monitor
          </Typography>
          <Typography variant="body1" color="text.secondary">
            Real-time monitoring of all microservices and infrastructure
          </Typography>
          {lastUpdate && (
            <Typography variant="caption" color="text.secondary">
              Last updated: {lastUpdate.toLocaleTimeString()}
            </Typography>
          )}
        </div>
        <IconButton onClick={fetchHealth} color="primary" disabled={loading}>
          <Refresh />
        </IconButton>
      </Box>

      {error && (
        <Alert severity="error" sx={{ mb: 3 }}>
          {error}
        </Alert>
      )}

      {loading && !healthData ? (
        <Box sx={{ display: 'flex', justifyContent: 'center', py: 4 }}>
          <CircularProgress />
        </Box>
      ) : (
        <Grid container spacing={3}>
          <Grid item xs={12} md={6}>
            {renderApiHealth('User API', healthData?.userApi)}
          </Grid>
          <Grid item xs={12} md={6}>
            {renderApiHealth('Payment API', healthData?.paymentApi)}
          </Grid>
        </Grid>
      )}
    </Container>
  );
}

export default HealthMonitor;
