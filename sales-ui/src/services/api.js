import axios from 'axios';

// Validate required environment variables
const USER_API_URL = import.meta.env.VITE_USER_API_URL;
const PAYMENT_API_URL = import.meta.env.VITE_PAYMENT_API_URL;

if (!USER_API_URL || !PAYMENT_API_URL) {
  throw new Error(
    'Missing required environment variables. Please create a .env file based on .env.example'
  );
}

// Create axios instance with default config
const createApiInstance = (baseURL, { onUnauthorized } = {}) => {
  const instance = axios.create({
    baseURL,
    headers: {
      'Content-Type': 'application/json',
    },
  });

  // Request interceptor to add auth token
  instance.interceptors.request.use(
    (config) => {
      const token = localStorage.getItem('token');
      if (token) {
        config.headers.Authorization = `Bearer ${token}`;
      }
      return config;
    },
    (error) => Promise.reject(error)
  );

  // Response interceptor for error handling
  instance.interceptors.response.use(
    (response) => response,
    (error) => {
      if (error.response?.status === 401 && onUnauthorized) {
        onUnauthorized(error);
      }
      return Promise.reject(error);
    }
  );

  return instance;
};

const userApi = createApiInstance(USER_API_URL, {
  onUnauthorized: () => {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    window.location.href = '/login';
  },
});
const paymentApi = createApiInstance(PAYMENT_API_URL);

// User API Services
export const userService = {
  // Authentication
  authenticate: (usernameOrEmail, password) =>
    userApi.post('/api/User/authenticate', { usernameOrEmail, password }),

  validateToken: () => userApi.post('/api/User/validate-token'),

  extendToken: () => userApi.post('/api/User/extend-token'),

  // User CRUD
  getAllUsers: (config = {}) => userApi.get('/api/User', config),

  getUserById: (id, config = {}) => userApi.get(`/api/User/by-id/${id}`, config),

  getUserByUsername: (username, config = {}) => userApi.get(`/api/User/${username}`, config),

  createUser: (userData, config = {}) => userApi.post('/api/User', userData, config),

  updateUser: (username, userData, config = {}) => userApi.put(`/api/User/${username}`, userData, config),

  partialUpdateUser: (username, updates, config = {}) => userApi.patch(`/api/User/${username}`, updates, config),

  deleteUser: (username, config = {}) => userApi.delete(`/api/User/${username}`, config),
};

// Payment API Services
export const paymentService = {
  validateCard: (cardNumber) =>
    paymentApi.post('/api/CardPayment/validate', { cardNumber }),

  getHealth: () => paymentApi.get('/health'),
};

// Health Check Services
export const healthService = {
  getUserApiHealth: () => userApi.get('/health'),
  
  getPaymentApiHealth: () => paymentApi.get('/health'),

  getAllHealth: async () => {
    const [userHealth, paymentHealth] = await Promise.allSettled([
      healthService.getUserApiHealth(),
      healthService.getPaymentApiHealth(),
    ]);

    return {
      userApi: {
        status: userHealth.status === 'fulfilled' ? 'success' : 'error',
        data: userHealth.status === 'fulfilled' ? userHealth.value.data : null,
        error: userHealth.status === 'rejected' ? userHealth.reason.message : null,
      },
      paymentApi: {
        status: paymentHealth.status === 'fulfilled' ? 'success' : 'error',
        data: paymentHealth.status === 'fulfilled' ? paymentHealth.value.data : null,
        error: paymentHealth.status === 'rejected' ? paymentHealth.reason.message : null,
      },
    };
  },
};

export default {
  userService,
  paymentService,
  healthService,
};
