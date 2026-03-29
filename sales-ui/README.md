# Sales UI - Professional Admin Dashboard

A modern React 19 frontend application with Tailwind CSS and DaisyUI for the SalesSystem microservices architecture.

## 🚀 Features

### UI/UX **Tailwind CSS & DaisyUI**

- **Tailwind CSS**: A utility-first CSS framework for rapid UI development.
- **DaisyUI**: A component library for Tailwind CSS to build beautiful and responsive interfaces.
- Works seamlessly on desktop, tablet, and mobile.
- Professional sidebar navigation with app bar.
- Customizable themes.

### Core Features
- **React 19** - Latest React with new features
- **Vite** - Lightning-fast build tool
- **React Router v6** - Nested routing with protected routes
- **Axios** - Centralized API service layer with interceptors
- **Session Management** - Automatic token validation and expiry handling
- **Authentication** - Token-based auth with UserAPI
- **User Registration** - Self-service account creation

### Application Features
- **Card Validation** - Real-time credit card validation with PaymentAPI
- **User Management** (Admin Only) - Full CRUD operations for users
- **Health Monitoring** (Admin Only) - Real-time infrastructure health checks
- **Role-Based Access Control** - Admin and User roles with feature restrictions
- **Session Extension** - User-controlled session renewal with warnings

## 📦 Installation

```bash
# 1. Install dependencies
npm install

# 2. Set up environment variables
#    Copy .env.example to .env
copy .env.example .env    # Windows
# or
cp .env.example .env      # Linux/Mac

# 3. Start development server
npm run dev
```

The application will be available at `http://localhost:3000`

### ⚙️ Environment Configuration

**IMPORTANT:** The app requires a `.env` file with API URLs. 

- `.env` - Your actual configuration (git-ignored for security)
- `.env.example` - Template showing required variables (committed to git)

**Required Variables:**
```env
VITE_USER_API_URL=http://localhost:5160
VITE_PAYMENT_API_URL=http://localhost:5159
VITE_SESSION_CHECK_INTERVAL=30000
VITE_SESSION_WARNING_MINUTES=5
```

**Why?**
- ✅ **Security**: Keeps sensitive URLs out of git
- ✅ **Flexibility**: Easy environment switching (dev/staging/prod)
- ✅ **Best Practice**: Industry-standard configuration management

**Important Notes:**
- `.env` is git-ignored and never committed
- `.env.example` is tracked as documentation
- App will fail with clear error if .env is missing
- No hardcoded fallback URLs for security

## 🏗️ Build

```bash
# Build for production
npm run build

# Preview production build
npm run preview
```

## 🔌 API Integration

The application integrates with:

- **UserAPI** (configured via `VITE_USER_API_URL`) - Authentication and user management
- **PaymentAPI** (configured via `VITE_PAYMENT_API_URL`) - Credit card validation

### Proxy Configuration

Vite is configured to proxy API requests:

- `/api/user/*` → UserAPI (port 5160)
- `/api/payment/*` → PaymentAPI (port 5159)

## 🎨 Features

### Authentication
- Login with username/email and password
- Token-based authentication
- Secure token storage
- Auto-redirect based on auth state

### Card Validation
- Real-time credit card validation
- Support for Visa, MasterCard, Amex, Discover
- Masked card number display
- Card type detection

### Session Management
- **Automatic Validation**: Token validation every 30 seconds
- **Expiry Warnings**: Visual alerts when session expires in ≤5 minutes
- **Session Extension**: One-click session renewal
- **Secure Logout**: Automatic cleanup on expiry

## 🧪 Test Credentials

**Admin User:**
- Email: admin@test.com
- Password: Admin123!

**Regular User:**
- Email: user@test.com
- Password: User123!

## 🧪 Test Card Numbers

- **Visa:** 4532015112830366
- **MasterCard:** 5425233430109903
- **Amex:** 374245455400126
- **Discover:** 6011000991300009

## 📁 Project Structure

```
sales-ui/
├── src/
│   ├── components/
│   │   ├── Login.jsx           # Login component
│   │   ├── Login.css           # Login styles
│   │   ├── Dashboard.jsx       # Dashboard component
│   │   ├── Dashboard.css       # Dashboard styles
│   │   └── SessionManager.jsx  # Session management component
│   ├── App.jsx                 # Main App component
│   ├── App.css                 # App styles
│   ├── main.jsx                # Entry point
│   └── index.css               # Global styles
├── index.html                  # HTML template
├── vite.config.js              # Vite configuration
├── package.json                # Dependencies
└── README.md                   # This file
```

## 🔒 Security

- Token stored in localStorage
- Authorization header on API requests
- Protected routes with authentication checks
- CORS handled by backend services

## 🌐 Environment Variables

Create a `.env` file in the root directory:

```env
VITE_USERAPI_URL=http://localhost:5160
VITE_PAYMENTAPI_URL=http://localhost:5159
```

## 📝 Scripts

- `npm run dev` - Start development server
- `npm run build` - Build for production
- `npm run preview` - Preview production build
- `npm run lint` - Run ESLint

## 🔄 Session Management Implementation

### Architecture
```
App.jsx (Main)
├── SessionManager (Background)
│   ├── Token Validation (every 30s)
│   ├── Expiry Detection (≤5 min warning)
│   └── Session Extension Handler
└── Dashboard.jsx (UI)
    ├── Warning Banner (expiry alerts)
    └── Extend Button (session renewal)
```

### Key Components

**SessionManager.jsx**
- Background component that monitors session health
- Validates tokens with UserAPI every 30 seconds
- Triggers warnings when sessions expire soon
- Handles session extension requests

**Dashboard.jsx Updates**
- Displays session expiry warnings
- Provides "Extend Session" button
- Shows remaining time until expiry

### API Integration

```javascript
// Token validation
POST /api/User/validate-token
→ Returns: isValid, expiryTime, minutesUntilExpiry, isExpiringSoon

// Session extension  
POST /api/User/extend-token
→ Returns: newToken, expiryTime, minutesUntilExpiry
```

## 🔧 Technologies

- React 19.0
- Vite 5.4
- React Router DOM 6.22
- Axios 1.6
- ESLint 9.9

## 🤝 Contributing

1. Ensure backend services (UserAPI and PaymentAPI) are running
2. Start the development server
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📄 License

Part of the SalesSystem enterprise solution.
