# AutoBudget AI - Complete Workspace Setup

A full-stack financial management application with automatic bank synchronization and AI-powered insights.

## 🏗️ Project Structure

```
AutoBudget AI/
├── backend/                     # .NET Core 8.0 API
│   ├── src/
│   │   ├── AutoBudget.API/     # REST API & Controllers
│   │   ├── AutoBudget.Core/    # Business Logic
│   │   ├── AutoBudget.Infrastructure/ # Services & Repositories
│   │   └── AutoBudget.Data/    # Database Context & Migrations
│   ├── tests/                   # Unit & Integration Tests
│   └── AutoBudget.sln          # Solution File
│
├── frontend/                    # Next.js 14 Application
│   ├── src/
│   │   ├── app/                # Pages & Layouts
│   │   ├── components/         # React Components
│   │   ├── lib/                # Utilities & API Client
│   │   ├── hooks/              # Custom React Hooks
│   │   └── styles/             # CSS & Tailwind
│   └── package.json            # Dependencies
│
├── docker/                      # Docker Configuration
│   ├── Dockerfile.backend      # Backend Container
│   └── Dockerfile.frontend     # Frontend Container
│
├── .github/
│   └── workflows/              # CI/CD Pipelines
│
├── scripts/                     # Setup & Migration Scripts
│
├── docs/                        # Documentation
│
├── docker-compose.yml          # Multi-container Setup
├── .env.example                # Environment Template
└── README.md                    # This File
```

## 🚀 Quick Start

### Prerequisites
- Docker & Docker Compose
- .NET 8.0 SDK
- Node.js 18+
- SQL Server (or use Docker)

### Option 1: Docker Compose (Recommended)

```bash
# Copy environment file
cp .env.example .env

# Start all services
docker-compose up -d

# Access applications
# Frontend: http://localhost:3000
# Backend API: http://localhost:5000
# Swagger Docs: http://localhost:5000/swagger
```

### Option 2: Local Development

**Backend Setup:**
```bash
cd backend

# Restore dependencies
dotnet restore

# Update database
dotnet ef database update --project src/AutoBudget.Data

# Run API
dotnet run --project src/AutoBudget.API
```

**Frontend Setup:**
```bash
cd frontend

# Install dependencies
npm install

# Start development server
npm run dev
```

## 📊 Technology Stack

### Backend
- **Framework**: ASP.NET Core 8.0
- **Database**: SQL Server with Entity Framework Core
- **Logging**: Serilog
- **API Docs**: Swagger/OpenAPI
- **Testing**: xUnit, Moq, FluentAssertions
- **Patterns**: Clean Architecture, Repository Pattern, CQRS

### Frontend
- **Framework**: Next.js 14
- **UI/Styling**: Tailwind CSS
- **State Management**: Zustand
- **HTTP Client**: Axios
- **Data Fetching**: React Query
- **Charts**: Recharts
- **Authentication**: JWT (via localStorage)

### DevOps
- **Containerization**: Docker
- **Orchestration**: Docker Compose
- **CI/CD**: GitHub Actions
- **Deployment**: Azure Container Instances / App Service

## 🛠️ Development Setup

### Automated Setup
```bash
# Linux/Mac
chmod +x scripts/setup-dev.sh
./scripts/setup-dev.sh

# Windows
scripts\setup-dev.bat
```

### Manual Setup
1. Install prerequisites
2. Copy `.env.example` to `.env`
3. Run Docker Compose
4. Apply database migrations
5. Install frontend dependencies

## 📦 Key Features

### Backend Services
- **User Management** - Registration, authentication, JWT tokens
- **Bank Account Integration** - Plaid API integration for synchronization
- **Transaction Management** - Automatic categorization and tracking
- **Budget Management** - Budget creation and spending monitoring
- **AI Insights** - OpenAI integration for financial recommendations

### Frontend Features
- **Dashboard** - Overview of accounts, transactions, and budgets
- **Transaction Management** - View and filter transactions
- **Budget Tracking** - Monitor spending against budgets
- **AI Insights** - View AI-generated financial recommendations
- **Bank Sync** - Connect and sync bank accounts
- **User Authentication** - Secure login and registration

## 🗄️ Database

### Entity Relationships
```
User (1)
├── BankAccount (N)
│   └── Transaction (N)
├── Budget (N)
├── SpendingInsight (N)
└── Transaction (N)
```

### Core Tables
- **Users** - User profiles and authentication
- **BankAccounts** - Linked bank accounts with Plaid tokens
- **Transactions** - Financial transactions with categorization
- **Budgets** - Budget definitions and limits
- **SpendingInsights** - AI-generated insights and recommendations

### Audit Fields
All entities include:
- `Id` (GUID)
- `CreatedAt` (DateTime)
- `UpdatedAt` (DateTime)
- `IsDeleted` (Boolean for soft deletes)

## 🔐 Configuration

### Environment Variables
See `.env.example` for all available configurations:

```env
# Backend
ASPNETCORE_ENVIRONMENT=Development
Jwt__SecretKey=your-secret-key
ConnectionStrings__DefaultConnection=...

# Frontend
NEXT_PUBLIC_API_URL=http://localhost:5000/api
NODE_ENV=development
```

## 📡 API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login user

### Bank Accounts
- `GET /api/bankaccounts/{userId}` - Get user's accounts
- `POST /api/bankaccounts/{accountId}/sync` - Sync transactions

### Transactions
- `GET /api/transactions/user/{userId}` - Get transactions
- `GET /api/transactions/user/{userId}?startDate=...&endDate=...` - Date range filter

### Budgets
- `GET /api/budgets/user/{userId}` - Get budgets
- `POST /api/budgets` - Create budget
- `PUT /api/budgets/{id}` - Update budget

### Insights
- `GET /api/insights/user/{userId}` - Get AI insights
- `POST /api/insights/generate` - Generate new insights

## 🧪 Testing

### Backend Unit Tests
```bash
dotnet test backend/tests/AutoBudget.UnitTests
```

### Backend Integration Tests
```bash
dotnet test backend/tests/AutoBudget.IntegrationTests
```

### Frontend Tests
```bash
cd frontend
npm test
```

## 🚀 Deployment

### Docker Build
```bash
# Build all services
docker-compose build

# Build specific service
docker build -f docker/Dockerfile.backend .
docker build -f docker/Dockerfile.frontend .
```

### CI/CD Pipeline
Pipeline automatically runs on:
- Push to main/develop branches
- Pull requests

Actions:
- Unit tests
- Code linting
- Build compilation
- Docker image building & pushing

### Production Deployment
1. Create tag: `git tag v1.0.0`
2. Push tag: `git push origin v1.0.0`
3. GitHub Actions automatically deploys to Azure

## 📚 Documentation

- [Backend Architecture](backend/ARCHITECTURE.md)
- [Frontend Setup](frontend/README.md)
- [Database Schema](docs/DATABASE.md)
- [API Documentation](docs/API.md)
- [Deployment Guide](docs/DEPLOYMENT.md)

## 🔗 External Integrations

### Plaid
- Secure bank account connection
- Transaction synchronization
- Account verification

### OpenAI
- Spending analysis
- Budget recommendations
- Anomaly detection

## 🤝 Contributing

1. Create feature branch: `git checkout -b feature/your-feature`
2. Commit changes: `git commit -am 'Add your feature'`
3. Push to branch: `git push origin feature/your-feature`
4. Submit pull request

## 📝 License

Proprietary - AutoBudget AI Team

## 🆘 Support

For issues and questions:
1. Check documentation in [docs/](docs/)
2. Review existing GitHub issues
3. Create new issue with details

## 🎯 Roadmap

- [ ] Mobile app (React Native)
- [ ] Advanced analytics
- [ ] Bill payment integration
- [ ] Investment tracking
- [ ] Multi-currency support
- [ ] API rate limiting & optimization
- [ ] Advanced security features

---

**Version**: 1.0.0  
**Last Updated**: April 3, 2026  
**Status**: Production Ready 🎉
