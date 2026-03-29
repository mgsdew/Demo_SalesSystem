import { useState, useEffect } from 'react';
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
        return <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6 text-success" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" /></svg>;
      case 'degraded':
        return <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6 text-warning" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" /></svg>;
      case 'unhealthy':
        return <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6 text-error" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M10 14l2-2m0 0l2-2m-2 2l-2-2m2 2l2 2m7-2a9 9 0 11-18 0 9 9 0 0118 0z" /></svg>;
      default:
        return <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6 text-error" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M10 14l2-2m0 0l2-2m-2 2l-2-2m2 2l2 2m7-2a9 9 0 11-18 0 9 9 0 0118 0z" /></svg>;
    }
  };

  const getStatusColor = (status) => {
    switch (status?.toLowerCase()) {
      case 'healthy':
        return 'badge-success';
      case 'degraded':
        return 'badge-warning';
      case 'unhealthy':
        return 'badge-error';
      default:
        return 'badge-error';
    }
  };

  const renderApiHealth = (apiName, apiData) => {
    if (!apiData || apiData.status === 'error') {
      return (
        <div className="card bg-base-100 shadow-xl">
          <div className="card-body">
            <div className="flex items-center mb-2">
              <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6 text-error mr-2" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M10 14l2-2m0 0l2-2m-2 2l-2-2m2 2l2 2m7-2a9 9 0 11-18 0 9 9 0 0118 0z" /></svg>
              <h2 className="card-title">{apiName}</h2>
              <div className="badge badge-error ml-auto">Offline</div>
            </div>
            <div className="alert alert-error">
              <div>
                <span>{apiData?.error || 'Service is unavailable'}</span>
              </div>
            </div>
          </div>
        </div>
      );
    }

    const healthInfo = apiData.data;
    const overallStatus = healthInfo?.status || 'Unhealthy';

    return (
      <div className="card bg-base-100 shadow-xl">
        <div className="card-body">
          <div className="flex items-center mb-2">
            {getStatusIcon(overallStatus)}
            <h2 className="card-title ml-2">{apiName}</h2>
            <div className={`badge ${getStatusColor(overallStatus)} ml-auto`}>{overallStatus}</div>
          </div>
          <ul className="list-disc list-inside">
            {healthInfo.results && Object.entries(healthInfo.results).map(([name, check]) => (
              <li key={name} className="flex items-center">
                {getStatusIcon(check.status)}
                <span className="ml-2">{name}: {check.status}</span>
                <span className="text-gray-500 text-sm ml-auto">{check.duration}</span>
              </li>
            ))}
          </ul>
        </div>
      </div>
    );
  };

  return (
    <div>
      <div className="flex justify-between items-center mb-6">
        <div>
          <h1 className="text-4xl font-bold">Health Monitor</h1>
          <p className="text-base-content">Real-time status of system services</p>
        </div>
        <button className="btn btn-primary btn-circle" onClick={fetchHealth}>
          <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M4 4v5h5M20 20v-5h-5M4 4l16 16" /></svg>
        </button>
      </div>

      {error && (
        <div className="alert alert-error shadow-lg mb-4">
          <div>
            <svg xmlns="http://www.w3.org/2000/svg" className="stroke-current flex-shrink-0 h-6 w-6" fill="none" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M10 14l2-2m0 0l2-2m-2 2l-2-2m2 2l2 2m7-2a9 9 0 11-18 0 9 9 0 0118 0z" /></svg>
            <span>{error}</span>
          </div>
        </div>
      )}

      {loading ? (
        <div className="flex justify-center py-4">
          <span className="loading loading-lg"></span>
        </div>
      ) : (
        healthData && (
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            {renderApiHealth('User API', healthData.userApi)}
            {renderApiHealth('Payment API', healthData.paymentApi)}
            {renderApiHealth('RabbitMQ', healthData.rabbitMq)}
            {renderApiHealth('Database', healthData.database)}
          </div>
        )
      )}
      {lastUpdate && (
        <p className="text-center text-sm text-gray-500 mt-4">
          Last updated: {lastUpdate.toLocaleTimeString()}
        </p>
      )}
    </div>
  );
}

export default HealthMonitor;

