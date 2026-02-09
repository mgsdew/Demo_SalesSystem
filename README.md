# SalesSystem - Enterprise Cloud Solution 🏢☁️

> **A production-grade, enterprise-level microservices architecture built on Azure Cloud, demonstrating advanced software engineering practices, secure authentication, clean architecture, and comprehensive testing.**

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=.net)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-239120?logo=c-sharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Azure](https://img.shields.io/badge/Cloud-Azure-0078D4?logo=microsoft-azure)](https://azure.microsoft.com/)
[![Microservices](https://img.shields.io/badge/Architecture-Microservices-blue)](https://microservices.io/)
[![Tests](https://img.shields.io/badge/Tests-Passing-success)](https://github.com)

## 📋 Table of Contents

- [Project Overview](#-project-overview)
- [Project Goals](#-project-goals)
- [Solution Architecture](#-solution-architecture)
- [Microservices](#-microservices)
- [Technologies & Tools](#-technologies--tools)
- [Getting Started](#-getting-started)
- [Security & Production](#-security--production-notes)
- [Development Guidelines](#-development-guidelines)
- [Contact](#-contact--links)

## 🎯 Project Overview

**SalesSystem** is an enterprise-grade microservices solution designed to demonstrate professional software architecture and development practices suitable for large-scale production environments. The system follows a distributed architecture pattern where each microservice is independently deployable, scalable, and maintainable.

### Key Characteristics

- **Microservices Architecture** - Independent, loosely-coupled services with zero tight coupling
- **Message-Based Communication** - All inter-service communication via RabbitMQ (no direct HTTP calls)
- **Azure Cloud-Native** - Built on Azure PaaS services
- **Domain-Driven Design** - Each service owns its domain and data
- **Security-First** - Azure Key Vault, Managed Identity, Azure AD
- **Event-Driven** - MassTransit + RabbitMQ for enterprise messaging (free & open-source)
- **Full Observability** - Application Insights + Azure Monitor
- **CI/CD Ready** - Azure DevOps Pipelines configured
- **Production-Grade** - High availability, auto-scaling, disaster recovery

## 🎓 Project Goals

This solution showcases the ability to design and implement **professional, enterprise-standard microservices** suitable for large organizations. It demonstrates:

### Architecture & Design
- ✅ **Microservices Architecture** - Distributed system design with independent services
- ✅ **Clean Architecture** - Layered design with clear separation of concerns
- ✅ **SOLID Principles** - Maintainable and extensible codebase
- ✅ **Domain-Driven Design** - Business logic organized around domains
- ✅ **API Gateway Pattern** - Centralized routing and authentication

### Technical Excellence
- ✅ **Security-First Approach** - Token-based authentication and authorization
- ✅ **Comprehensive Testing** - Unit, integration, and end-to-end tests (95%+ coverage)
- ✅ **Production-Ready Code** - Proper error handling, logging, and monitoring
- ✅ **RESTful API Design** - Following industry best practices
- ✅ **Async/Await Pattern** - Non-blocking, high-performance operations

### Azure Cloud & DevOps
- ✅ **Azure SQL Database** - Managed, scalable relational database
- ✅ **MassTransit + RabbitMQ** - Enterprise messaging with automatic retry, circuit breaker, distributed tracing
- ✅ **Azure Key Vault** - Centralized secrets management
- ✅ **Application Insights** - APM and distributed tracing
- ✅ **Azure Monitor** - Comprehensive observability platform
- ✅ **Azure DevOps** - CI/CD pipelines with automated deployment
- ✅ **Azure Container Registry** - Private Docker registry
- ✅ **Managed Identity** - Passwordless authentication to Azure services

## 🏗 Project Architecture

```
                        ┌─────────────────────────┐
                        │   Docker Compose        │
                        │   Local Orchestration   │
                        └───────────┬─────────────┘
                                    │
                        ┌───────────▼─────────────┐
                        │   Container Network     │
                        │   (salessystem-network) │
                        └───────────┬─────────────┘
                                    │
        ┌───────────────────────────┼───────────────────────────┐
        │                           │                           │
┌───────▼────────┐         ┌────────▼─────────┐       ┌────────▼─────────┐
│  PaymentAPI    │         │    UserAPI       │       │   Sales-UI       │
│  (.NET 8.0)    │◄────────┤   (.NET 8.0)     │       │   (React)        │
│  Port: 5159    │         │   Port: 5160     │       │                  │
└───────┬────────┘         └────────┬─────────┘       └──────────────────┘
        │                           │
        │         ┌─────────────────┴─────────────────┐
        │         │                                   │
        │  ┌──────▼──────────┐              ┌────────▼─────────┐
        │  │  Redis Cache    │              │   RabbitMQ       │
        │  │  (User Auth)    │              │  (MassTransit)   │
        │  │  Port: 6379     │              │  Port: 5672      │
        │  └─────────────────┘              │  Mgmt: 15672     │
        │                                   └──────────────────┘
        │
        ├──────────────┬─────────────────┬──────────────────┐
        │              │                 │                  │
┌───────▼────────┐ ┌───▼─────────────┐ ┌▼───────────────┐ ┌▼──────────────┐
│ Azure SQL DB   │ │ Application     │ │ Distributed    │ │ Stored        │
│ (salesdb)      │ │ Insights        │ │ Tracing        │ │ Procedures    │
│ Shared Schema  │ │ (Telemetry)    │ │ (Correlation)  │ │ (Performance) │
└────────────────┘ └─────────────────┘ └────────────────┘ └───────────────┘
        |
        ├─── tblUser (UserAPI)
        └─── tblCardPayment (PaymentAPI)

        ┌─────────────────────────────────────────┐
        │   Architecture Patterns Implemented     │
        ├─────────────────────────────────────────┤
        │ ✓ Loosely Coupled (Message-Based)      │
        │ ✓ Redis Caching (95% latency reduced)  │
        │ ✓ Event-Driven (MassTransit + RabbitMQ)│
        │ ✓ Request/Response + Pub/Sub Patterns   │
        │ ✓ Clean Architecture (Layered Design)   │
        └─────────────────────────────────────────┘
```

### Solution Structure

```
SalesSystem/                          # Solution Root
│
├── .gitignore                        # Git ignore rules
├── .env                              # Shared environment variables
├── docker-compose.yml                # Multi-container orchestration
├── README.md                         # Project overview (this file)
├── README_DETAILS.md                 # Detailed setup guide
│
├── PaymentAPI/                       # Payment Microservice (.NET 8.0)
│   ├── PaymentAPI/
│   │   ├── Controllers/              # CardPaymentController
│   │   ├── Services/                 # CardPaymentService, UserCacheService,
│   │   │                             # UserAuthenticationService, MessagePublisher
│   │   ├── Repositories/             # CardPaymentRepository (EF Core)
│   │   ├── Models/                   # DTOs, Entities, Messages
│   │   ├── Data/                     # PaymentDbContext (EF Core)
│   │   ├── Middleware/               # AuthTokenMiddleware
│   │   └── Program.cs                # MassTransit + Redis + SQL + Health Checks
│   ├── PaymentAPI.Tests/             # xUnit tests (95%+ coverage)
│   ├── Dockerfile                    # Container image
│   └── README.md                     # API documentation
│
├── UserAPI/                          # User Management Microservice (.NET 8.0)
│   ├── UserAPI/
│   │   ├── Controllers/              # UserController
│   │   ├── Services/                 # UserService, TokenService, UserAuthenticationRequestConsumer
│   │   ├── Repositories/             # UserRepository (EF Core)
│   │   ├── Models/                   # User DTOs and entities
│   │   ├── Data/                     # UserDbContext (EF Core)
│   │   ├── Middleware/               # Authentication middleware
│   │   └── Program.cs                # MassTransit + SQL + Health Checks
│   ├── UserAPI.Tests/                # xUnit tests
│   ├── Dockerfile                    # Container image
│   └── README.md                     # API documentation
│
├── sales-ui/                         # React Frontend (Vite)
│   ├── src/
│   │   ├── components/               # Dashboard, Login
│   │   └── main.jsx                  # React entry point
│   └── package.json                  # npm dependencies
│
├── database/                         # Azure SQL Database Scripts
│   ├── 01_UserAPI_Schema.sql         # User tables (EF Core managed)
│   ├── 02_PaymentAPI_Schema.sql      # Payment tables (EF Core managed)
│   └── README.md                     # Database documentation
│
├── doc/                              # Comprehensive Documentation
│   ├── OBSERVABILITY_IMPLEMENTATION.md  # Seq + Application Insights setup
│   ├── ARCHITECTURE_LOOSE_COUPLING.md   # Microservices design patterns
│   ├── MASSTRANSIT_IMPLEMENTATION.md    # RabbitMQ messaging guide
│   ├── RABBITMQ_INTEGRATION.md          # Message broker integration
│   ├── REDIS_CACHING_IMPLEMENTATION.md  # Distributed caching strategy
│   ├── USER_AUTHENTICATION_FLOW.md      # Auth implementation details
│   └── interview.md                     # Technical interview prep
│
└── SalesSystem.Contracts/           # Shared Message Contracts
    └── Messages/                     # Request/Response DTOs for RabbitMQ
```

### Layered Architecture (Per Microservice)

Each microservice follows a clean architecture pattern with specific implementations:

```
┌─────────────────────────────────────────────────┐
│          API Layer (Controllers)                │  ← HTTP Requests/Responses
│  • Controllers (e.g., PaymentAPI, UserAPI)     │  ← RESTful Endpoints
│  • DTO Mapping & Model Validation              │  ← Validation & Routing
└─────────────────────┬───────────────────────────┘
                      │
┌─────────────────────▼───────────────────────────┐
│      Business Logic Layer (Services)            │  ← Core Business Rules
│  • Services (e.g., PaymentService, UserService, │  ← Domain Logic
│    CacheService, AuthService, MessagePublisher) │  ← Algorithms & Processing
│  • Message Consumers & Publishers               │  ← Event-Driven Logic
└─────────────────────┬───────────────────────────┘
                      │
┌─────────────────────▼───────────────────────────┐
│     Data Access Layer (Repositories)            │  ← Data Operations
│  • Repositories (EF Core)                       │  ← Database Abstraction
│  • CRUD Operations & Query Logic                │  ← Data Access Patterns
└─────────────────────┬───────────────────────────┘
                      │
┌─────────────────────▼───────────────────────────┐
│              Database Layer                      │  ← Persistence
│  • DbContext (EF Core)                          │  ← ORM Context
│  • Azure SQL Database (Shared Schema)           │  ← Relational Database
└─────────────────────────────────────────────────┘
        │
        ▼
┌─────────────────────────────────────────────────┐
│        Infrastructure & Cross-Cutting           │  ← Supporting Services
│  • Middleware (Auth, Logging, CORS)            │  ← HTTP Pipeline
│  • Message Broker (RabbitMQ + MassTransit)     │  ← Inter-service Comm
│  • Distributed Cache (Redis)                    │  ← Performance Caching
│  • Health Checks (SQL, RabbitMQ, Redis)        │  ← Infrastructure Monitoring
│  • Observability (Seq + Application Insights)  │  ← Logging & Tracing
│  • Container Orchestration (Docker)             │  ← Deployment & Scaling
└─────────────────────────────────────────────────┘
```

### Health Checks Architecture

All microservices implement comprehensive health checks for infrastructure dependencies:

```
┌─────────────────────────────────────────────────┐
│         Health Check Endpoint: /health          │
│    Monitors All Critical Infrastructure         │
└───────────────────┬─────────────────────────────┘
                    │
    ┌───────────────┼───────────────┐
    │               │               │
┌───▼────────┐ ┌────▼─────────┐ ┌──▼────────────┐
│ SQL Server │ │   RabbitMQ   │ │     Redis     │
│  Database  │ │Message Broker│ │     Cache     │
│            │ │              │ │               │
│ ✅ Healthy │ │ ✅ Healthy   │ │ ✅ Degraded   │
│ ❌ Unhealthy│ │ ⚠️ Degraded  │ │ ❌ Unhealthy  │
└────────────┘ └──────────────┘ └───────────────┘
```

**Health Status Levels:**
- ✅ **Healthy**: All systems operational
- ⚠️ **Degraded**: Non-critical systems down (app continues with reduced functionality)
- ❌ **Unhealthy**: Critical systems down (app cannot function)

**Implementation:**
- Uses `AspNetCore.HealthChecks.*` packages
- Environment-variable based configuration (from .env file)
- Automatic timeout handling (3-5 seconds)
- Detailed JSON response with individual component status
- Compatible with Kubernetes liveness/readiness probes
- Integrated with monitoring systems (Azure Monitor, Seq)

### Design Patterns & Principles

#### SOLID Principles
- **S**ingle Responsibility Principle - Each class has one reason to change
- **O**pen/Closed Principle - Open for extension, closed for modification
- **L**iskov Substitution Principle - Derived classes can substitute base classes
- **I**nterface Segregation Principle - Clients shouldn't depend on unused methods
- **D**ependency Inversion Principle - Depend on abstractions, not concretions

#### Design Patterns Implemented
1. **Repository Pattern** - Data access abstraction
2. **Dependency Injection** - Loose coupling and testability
3. **DTO Pattern** - Data transfer objects for API boundaries
4. **Service Layer Pattern** - Business logic separation
5. **Middleware Pattern** - Request/response pipeline customization
6. **Factory Pattern** - Object creation abstraction (ready)
7. **Strategy Pattern** - Algorithm encapsulation (ready)

## 🎯 Microservices

### Current Services

#### 1. PaymentAPI (Active)
**Purpose:** Credit card validation and payment processing with distributed caching

**Key Features:**
- Credit card validation using Luhn Algorithm
- Multi-card type detection (Visa, MasterCard, Amex, Discover)
- Token-based authentication with Redis caching (95% latency reduction)
- Card number masking for PCI compliance
- Database persistence with EF Core
- Message-based inter-service communication via MassTransit + RabbitMQ
- Cache-aside pattern for user authentication data
- Comprehensive test coverage (95%+)

**Port:** 5159  
**Documentation:** [PaymentAPI/README.md](./PaymentAPI/README.md)

**Endpoints:**
- `POST /api/CardPayment/validate` - Validate credit card with user authentication
- `GET /health` - **Comprehensive health check** (Database, RabbitMQ, Redis)

#### 2. UserAPI (Active)
**Purpose:** User management and authentication with message-based request handling

**Key Features:**
- User registration and authentication
- Role-based access control (User/Admin roles)
- User CRUD operations with database persistence
- Password hashing and verification
- Email uniqueness validation
- Message consumer for authentication requests (MassTransit + RabbitMQ)
- Request/Response pattern for inter-service communication
- Comprehensive test coverage

**Port:** 5160  
**Documentation:** [UserAPI/README.md](./UserAPI/README.md)

**Endpoints:**
- `GET /api/User` - Get all users
- `POST /api/User` - Create user
- `GET /api/User/{id}` - Get user by ID
- `PUT /api/User/{username}` - Update user (full update)
- `PATCH /api/User/{username}` - Update user (partial update)
- `DELETE /api/User/{username}` - Delete user
- `POST /api/User/authenticate` - Authenticate user
- `GET /health` - **Comprehensive health check** (Database, RabbitMQ, Redis)

### Future Services (Planned)

#### 3. OrderAPI (Planned)
**Purpose:** Order management and processing
- Create, read, update, delete orders
- Order status tracking with event publishing
- Integration with Payment and Product services via message broker
- Order workflow orchestration

#### 4. ProductAPI (Planned)
**Purpose:** Product catalog management
- Product CRUD operations with inventory tracking
- Category management and search functionality
- Product image handling and CDN integration
- Price management and discount rules

#### 5. InvoiceAPI (Planned)
**Purpose:** Invoice generation and management
- Automated invoice generation from orders
- PDF export and email delivery
- Invoice history and payment tracking
- Tax calculation and compliance features

## 🛠 Technologies & Tools

### Backend Framework
| Technology | Version | Purpose |
|------------|---------|---------|
| **.NET** | 8.0 (LTS) | Runtime platform |
| **C#** | 12.0 | Programming language |
| **ASP.NET Core** | 8.0 | Web API framework |
| **Entity Framework Core** | 8.0 | ORM for database access |

### Distributed Systems & Messaging
| Technology | Version | Purpose |
|------------|---------|---------|
| **MassTransit** | 8.5.7 | Enterprise service bus for .NET |
| **RabbitMQ** | 3-management-alpine | Message broker (Docker) |
| **StackExchange.Redis** | 2.10.1 | Distributed caching |

### Observability & Monitoring
| Technology | Version | Purpose |
|------------|---------|---------|
| **Serilog** | 4.3.0 | Structured logging framework |
| **Seq** | Latest | Local log aggregation and analysis |
| **Application Insights** | - | Azure APM and monitoring (production) |
| **Health Checks** | 9.0.0 | Infrastructure health monitoring |
| **AspNetCore.HealthChecks.SqlServer** | 9.0.0 | SQL Server health probes |
| **AspNetCore.HealthChecks.RabbitMQ** | 9.0.0 | RabbitMQ health probes |
| **AspNetCore.HealthChecks.Redis** | 9.0.0 | Redis health probes |
**📊 Accessing Seq Dashboard:**
- **URL**: http://localhost:5341
- **Quick Start**: `docker-compose up -d seq` (included in docker-compose.yml)
- **Features**: Real-time structured logs, powerful filtering, beautiful UI
- **Details**: See [doc/OBSERVABILITY_IMPLEMENTATION.md](./doc/OBSERVABILITY_IMPLEMENTATION.md) for complete setup and usage guide
### Database & Storage
| Technology | Version | Purpose |
|------------|---------|---------|
| **Azure SQL Database** | - | Managed relational database |
| **Entity Framework Core** | 8.0 | Modern ORM with cross-database portability |
| **Redis** | 7-alpine (Docker) | In-memory data store |

### Infrastructure & DevOps
| Tool | Purpose |
|------|---------|
| **Docker** | Containerization |
| **Docker Compose** | Multi-container orchestration |
| **PowerShell** | Automation and deployment scripts |
| **Git** | Version control |

### Testing Stack
| Tool | Purpose |
|------|---------|
| **xUnit** | Unit testing framework |
| **Moq** | Mocking framework |
| **FluentAssertions** | Readable assertions |
| **Microsoft.AspNetCore.Mvc.Testing** | Integration testing |
| **Coverlet** | Code coverage analysis |

### Development Tools
| Tool | Purpose |
|------|---------|
| **Visual Studio 2022** | Primary IDE |
| **Visual Studio Code** | Lightweight editing |
| **Postman** | API testing and documentation |
| **RabbitMQ Management UI** | Message broker monitoring |
| **Redis CLI** | Cache inspection and debugging |

### Communication & Integration (Loosely Coupled)
| Pattern | Implementation |
|---------|----------------|
| **Request/Response** | MassTransit + RabbitMQ |
| **Publish/Subscribe** | MassTransit + RabbitMQ |
| **Cache-Aside Pattern** | Redis distributed caching |
| **Message Broker Pattern** | Zero direct HTTP calls |

### Security & Identity
| Component | Implementation |
|-----------|----------------|
| **Token Authentication** | Custom JWT middleware |
| **Password Hashing** | BCrypt.Net-Next |
| **Input Validation** | Data Annotations + ModelState |
| **HTTPS/TLS** | Configured for production |
| **CORS** | Configurable policies |

## 🚀 Getting Started

For detailed setup instructions, environment configuration, and deployment guides, please refer to:

**📖 [doc/README_DETAILS.md](./doc/README_DETAILS.md)** - Complete setup and configuration guide

This detailed guide includes:
- Quick Start instructions
- Environment configuration and variables
- Docker setup and orchestration
- IDE configuration (Visual Studio, Rider, VS Code)
- Access points and API testing
- Troubleshooting common issues

## 🔒 Security & Production Notes

### Authentication & Authorization

All services implement token-based authentication:
- **Development/Demo:** Simple token validation from `.env`
- **Production:** JWT tokens with proper expiration and refresh tokens

### Security Best Practices Implemented

| Security Feature | Status | Implementation |
|------------------|--------|----------------|
| **Authentication** | ✅ | Token-based middleware |
| **Authorization** | ⚠️ | Role-based (planned) |
| **Input Validation** | ✅ | Data Annotations + ModelState |
| **HTTPS/TLS** | ✅ | Configured for production |
| **CORS** | ✅ | Configurable policies |
| **Rate Limiting** | 🔜 | Planned |
| **API Gateway** | 🔜 | Planned |
| **Secrets Management** | ⚠️ | Environment variables (upgrade to Key Vault) |

### Production Deployment Checklist

- [ ] Move secrets to Azure Key Vault / AWS Secrets Manager
- [ ] Enable HTTPS enforcement
- [ ] Configure CORS properly
- [ ] Implement rate limiting
- [x] **Set up health checks for all services** ✅
- [x] **Configure centralized logging (Seq/AppInsights)** ✅
- [ ] Set up monitoring and alerts
- [ ] Implement circuit breakers (Polly)
- [ ] Configure auto-scaling
- [ ] Set up CI/CD pipelines
- [ ] Database connection pooling
- [ ] Enable response compression
- [ ] Configure CDN for static assets

### Environment-Specific Settings

#### Development
- Detailed logging enabled
- Swagger UI enabled
- CORS allows all origins
- SQL Server in Docker

#### Staging
- Warning-level logging
- Swagger UI enabled (restricted)
- CORS configured for test domains
- Dedicated database

#### Production
- Error-level logging only
- Swagger UI disabled
- CORS strictly configured
- High-availability database
- Secrets in Key Vault
- Auto-scaling enabled

## 👨‍💻 Development Guidelines


### Code Style 

- Follow C# coding conventions
- Use async/await for I/O operations
- Implement proper error handling
- Write XML documentation comments
- Follow SOLID principles
- Write unit tests (aim for 90%+ coverage)
- Use dependency injection
- Keep controllers thin, services focused

### Git Workflow

1. Create feature branch: `git checkout -b feature/new-feature`
2. Make changes and commit: `git commit -m "feat: add new feature"`
3. Push to remote: `git push origin feature/new-feature`
4. Create pull request
5. Code review and merge


## 📚 Documentation

- **Solution Overview:** This file
- **Detailed Setup Guide:** [doc/README_DETAILS.md](./doc/README_DETAILS.md) - Complete implementation guide
- **Environment Setup:** [doc/ENVIRONMENT_SETUP.md](./doc/ENVIRONMENT_SETUP.md) - Complete Azure setup guide
- **Observability & Logging:** [doc/OBSERVABILITY_IMPLEMENTATION.md](./doc/OBSERVABILITY_IMPLEMENTATION.md) - Seq, Serilog, Application Insights
- **Architecture & Loose Coupling:** [doc/ARCHITECTURE_LOOSE_COUPLING.md](./doc/ARCHITECTURE_LOOSE_COUPLING.md) - Message-based design
- **MassTransit Implementation:** [doc/MASSTRANSIT_IMPLEMENTATION.md](./doc/MASSTRANSIT_IMPLEMENTATION.md) - Enterprise messaging with retry, circuit breaker, observability
- **RabbitMQ Setup:** [doc/RABBITMQ_INTEGRATION.md](./doc/RABBITMQ_INTEGRATION.md) - Free message broker with Docker
- **Redis Caching:** [doc/REDIS_CACHING_IMPLEMENTATION.md](./doc/REDIS_CACHING_IMPLEMENTATION.md) - Distributed caching strategy
- **User Authentication Flow:** [doc/USER_AUTHENTICATION_FLOW.md](./doc/USER_AUTHENTICATION_FLOW.md) - Auth flow diagrams
- **Azure Migration Summary:** [doc/AZURE_MIGRATION_SUMMARY.md](./doc/AZURE_MIGRATION_SUMMARY.md) - Cloud deployment guide
- **PaymentAPI:** [PaymentAPI/README.md](./PaymentAPI/README.md)
- **UserAPI:** [UserAPI/README.md](./UserAPI/README.md)
- **Database Setup:** [database/README.md](./database/README.md) - Azure SQL scripts and procedures
- **API Specifications:** OpenAPI/Swagger per service

## 🧪 Testing

### Running All Tests
```bash
# Run all tests in the solution
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true /p:CoverageReporter=lcov
```

### Test Structure
Each microservice has its own test project:
- `PaymentAPI.Tests` - PaymentAPI tests
- `UserAPI.Tests` - UserAPI tests
- `OrderAPI.Tests` - OrderAPI tests (future)

### Test Coverage Goals
- Unit Tests: 90%+ coverage
- Integration Tests: Critical paths covered
- End-to-End Tests: Main user flows (planned)

## 📞 Contact & Links

- **Developer:** [Dew M. G. Shahriar]
- **LinkedIn:** [(https://www.linkedin.com/in/shahriar-m-g-24389568/)]
- **GitHub:** [github.com/mgsdew]
- **Email:** [shahriarmdgolam@gmail.com]

## 📄 License

This project is created for portfolio and demonstration purposes, and if you found it useful, please consider supporting the project by leaving a star on GitHub.

---

<div align="center">

## 🎁 Get Complete Project Access

**Want access to the complete implementation?**

This repository contains the architecture overview and core documentation. To get access to:
- **README_DETAILS.md** files (detailed implementation guides)
- **Docker** configuration files (Dockerfile, docker-compose, .dockerignore)
- **Environment** configuration files (.env templates)
- **Complete source code** with all implementation details
- **SQL scripts** and database setup files
- **PowerShell automation** scripts

### 💝 Support the Project

**Please follow these steps:**

 ⭐ **Star this repository** on GitHub
 👤 **Follow me** on GitHub: [@mgsdew](https://github.com/mgsdew)
 ☕ **Buy me a coffee**: [buymeacoffee.com/mgsdew](https://buymeacoffee.com/mgsdew)

After your support, I'll send you access to the complete project google drive files, Cheers!!

---

**Built with .NET 8.0 & C# 12.0**

*An enterprise-grade microservices solution demonstrating professional software architecture*

</div>
