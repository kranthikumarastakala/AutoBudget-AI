# AutoBudget AI - Backend Development Guide

## Folder Structure Overview

```
backend/
├── src/                          # Source code
│   ├── AutoBudget.API/          # Web API project
│   ├── AutoBudget.Core/         # Core business logic
│   ├── AutoBudget.Infrastructure/ # External services & repositories
│   └── AutoBudget.Data/         # EF Core & database
├── tests/                        # Test projects
├── docs/                         # Documentation
├── AutoBudget.sln              # Visual Studio solution file
├── README.md                    # Project documentation
├── .gitignore                   # Git ignore rules
└── ARCHITECTURE.md              # Architecture guide
```

## Project Files

### **Core Projects**

#### 1. **AutoBudget.API** (Web API)
- **Type**: ASP.NET Core 8.0 Web API
- **Key Folders**:
  - `Controllers/` - REST API endpoints
  - `Middleware/` - Request/response middleware
  - `DTOs/` - Data transfer objects
- **Files**:
  - `Program.cs` - Application startup & configuration
  - `appsettings.json` - Production configuration
  - `appsettings.Development.json` - Development-specific settings

#### 2. **AutoBudget.Core** (Business Logic)
- **Type**: .NET Class Library
- **Key Folders**:
  - `Entities/` - Domain models (User, Transaction, etc.)
  - `Interfaces/` - Service contracts
  - `Services/` - Business logic implementations
  - `Exceptions/` - Custom exception types
- **Purpose**: Contains pure business logic independent of frameworks

#### 3. **AutoBudget.Infrastructure** (Integration)
- **Type**: .NET Class Library
- **Key Folders**:
  - `Repositories/` - GenericRepository, UnitOfWork pattern
  - `Services/` - Infrastructure service implementations
  - `ExternalApis/` - Third-party API clients (Plaid, OpenAI)
- **Purpose**: Handles data access, external integrations, and infrastructure concerns

#### 4. **AutoBudget.Data** (Data Access)
- **Type**: .NET Class Library
- **Key Folders**:
  - `Migrations/` - EF Core database migrations
  - `Configurations/` - Entity Framework model configurations
- **Files**:
  - `AutoBudgetDbContext.cs` - Entity Framework DbContext
  - `DataServiceCollectionExtensions.cs` - DI registration
- **Purpose**: Database context and migration management

### **Test Projects**

#### 5. **AutoBudget.UnitTests**
- Unit tests for services and business logic
- Uses xUnit, Moq, FluentAssertions

#### 6. **AutoBudget.IntegrationTests**
- Integration tests for API endpoints
- Uses WebApplicationFactory for testing

### **Configuration Files**

- `AutoBudget.sln` - Visual Studio solution file containing all projects
- `*.csproj` - Project files with NuGet dependencies
- `appsettings.json` - Configuration for services, database, authentication
- `.gitignore` - Git ignore patterns

## Database Schema

### Entity Relationships

```
User (1)
├── (N) BankAccount
│    └── (N) Transaction
├── (N) Budget
├── (N) Transaction
└── (N) SpendingInsight
```

### Core Tables

1. **Users** - User profiles
2. **BankAccounts** - Linked bank accounts
3. **Transactions** - Transaction history
4. **Budgets** - Budget definitions
5. **SpendingInsights** - AI-generated insights

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "SQL Server connection string"
  },
  "Jwt": {
    "SecretKey": "Authentication secret",
    "Issuer": "Token issuer",
    "Audience": "Token audience"
  },
  "BankingApis": {
    "PlaidClientId": "Plaid API credentials"
  }
}
```

## Dependency Injection

Service registration occurs in `Program.cs`:
- API services in `AddInfrastructureServices()`
- EF Core DbContext in `AddDataServices()`

## Key Patterns

### Repository Pattern
- Generic repository for CRUD operations
- Repository interface: `IRepository<T>`

### Unit of Work Pattern
- Manages transactions and multiple repositories
- Interface: `IUnitOfWork`

### Service Layer Pattern
- Business logic separated in service classes
- Implements service interfaces

### Middleware Pattern
- `ErrorHandlingMiddleware` - Global exception handling
- CORS middleware for cross-origin requests

## Next Implementation Steps

1. **Complete Service Implementations** - Add business logic
2. **Database Migrations** - Create and apply EF Core migrations
3. **Authentication** - Implement JWT token generation
4. **External APIs** - Plaid & OpenAI integration
5. **Validation** - FluentValidation rules
6. **Tests** - Unit and integration tests
7. **Logging** - Serilog configuration
