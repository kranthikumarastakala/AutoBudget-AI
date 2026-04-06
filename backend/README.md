## AutoBudget AI - Backend Project

A production-level .NET Core 8.0 backend for AutoBudget AI, a smart money manager that works without manual entry.

### Project Structure

```
backend/
├── src/
│   ├── AutoBudget.API/              # REST API layer
│   │   ├── Controllers/             # API endpoints
│   │   ├── Middleware/              # HTTP middleware
│   │   ├── DTOs/                    # Data Transfer Objects
│   │   ├── Program.cs              # Application entry point
│   │   └── appsettings*.json       # Configuration
│   │
│   ├── AutoBudget.Core/             # Core business logic
│   │   ├── Entities/                # Domain entities
│   │   ├── Interfaces/              # Service contracts
│   │   ├── Services/                # Business logic
│   │   └── Exceptions/              # Custom exceptions
│   │
│   ├── AutoBudget.Infrastructure/   # External integrations
│   │   ├── Repositories/            # Data access patterns
│   │   ├── Services/                # Infrastructure services
│   │   ├── ExternalApis/            # Third-party integrations (Plaid, OpenAI)
│   │   └── Extensions/              # DI configuration
│   │
│   └── AutoBudget.Data/             # Data access & EF Core
│       ├── Migrations/              # Database migrations
│       ├── Configurations/          # Entity configurations
│       └── DbContext.cs             # Entity Framework context
│
├── tests/
│   ├── AutoBudget.UnitTests/        # Unit tests
│   └── AutoBudget.IntegrationTests/ # Integration tests
│
└── AutoBudget.sln                   # Solution file
```

### Architecture

**Clean Architecture** with **SOLID** principles:
- **Separation of Concerns**: Each layer has distinct responsibilities
- **Repository Pattern**: Data access abstraction
- **Unit of Work Pattern**: Transaction management
- **Dependency Injection**: Loose coupling
- **Global Exception Handling**: Centralized error management

### Layer Responsibilities

1. **API Layer**: HTTP handling, routing, validation, DTOs
2. **Core Layer**: Business logic, domain models, interfaces
3. **Infrastructure Layer**: Repository implementations, external APIs, services
4. **Data Layer**: Entity Framework Core, DbContext, migrations

### Key Features Implemented

- ✅ Modular project structure
- ✅ Entity Framework Core with SQL Server
- ✅ Generic repository pattern with Unit of Work
- ✅ Dependency injection setup
- ✅ Global exception handling middleware
- ✅ Structured logging (Serilog)
- ✅ API documentation (Swagger/OpenAPI)
- ✅ Comprehensive DTOs
- ✅ RESTful API controllers
- ✅ CORS configuration

### Services Architecture

**Core Domain Services:**
- `IUserService` - User authentication & registration
- `IBankAccountService` - Bank account management
- `ITransactionService` - Transaction retrieval & categorization
- `IBudgetService` - Budget creation & tracking
- `IAiInsightService` - AI-powered financial insights

### Technologies

- **.NET Core 8.0** - Framework
- **Entity Framework Core** - ORM
- **SQL Server** - Database
- **Serilog** - Logging
- **AutoMapper** - Object mapping
- **FluentValidation** - Input validation
- **MediatR** - Command/query pattern
- **Swagger/OpenAPI** - API documentation
- **xUnit + Moq** - Testing

### Configuration Files

**appsettings.json** includes:
```json
{
  "ConnectionStrings": "SQL Server connections",
  "Jwt": "Authentication settings",
  "BankingApis": "Plaid integration",
  "AiServices": "OpenAI integration"
}
```

### Getting Started

1. **Prerequisites**
   - .NET 8.0 SDK
   - SQL Server (LocalDB or full edition)
   - Visual Studio 2022 or VS Code

2. **Setup Database**
   ```powershell
   cd backend
   dotnet ef database update --project src/AutoBudget.Data
   ```

3. **Run Application**
   ```powershell
   dotnet run --project src/AutoBudget.API
   ```

4. **API Documentation**
   - Swagger UI: `https://localhost:5001/swagger`

### Database Schema

**Core Entities**:
- `User` - Application users
- `BankAccount` - Linked bank accounts
- `Transaction` - Financial transactions
- `Budget` - Spending budgets
- `SpendingInsight` - AI-generated insights

All entities inherit from `BaseEntity` with audit fields (CreatedAt, UpdatedAt, IsDeleted).

### API Endpoints (Planned)

**Authentication**
- `POST /api/auth/register` - Register user
- `POST /api/auth/login` - Login user

**Bank Accounts**
- `GET /api/bankaccounts/{userId}` - Get user accounts
- `POST /api/bankaccounts/{accountId}/sync` - Sync transactions

**Transactions**
- `GET /api/transactions/user/{userId}` - Get user transactions

**Budgets**
- `GET /api/budgets/user/{userId}` - Get user budgets

**Insights**
- `GET /api/insights/user/{userId}` - Get AI insights

### Next Steps

- Implement service business logic
- Add database migrations
- Integrate Plaid API for bank connections
- Integrate OpenAI API for insights
- Add authentication & authorization
- Write comprehensive tests
- Deploy to production

### Development Notes

- Use `appsettings.Development.json` for local development
- Logging configured to output to `logs/` directory
- Follow C# naming conventions and async/await patterns
- Add XML documentation to public APIs
- Use repository pattern for data access

---

**Version**: 1.0.0  
**Status**: Initial project setup complete
