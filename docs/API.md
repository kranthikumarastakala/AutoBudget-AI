# AutoBudget AI - API Documentation

## Base URL
- **Development**: `http://localhost:5000/api`
- **Production**: `https://api.autobudget.ai/api`

## Authentication

All endpoints require JWT token in the `Authorization` header:
```
Authorization: Bearer <token>
```

### Obtain Token
```http
POST /auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "password123"
}
```

Response:
```json
{
  "token": "eyJhbGc...",
  "refreshToken": "eyJhbGc...",
  "expiresIn": 3600
}
```

## API Endpoints

### Health Check
```http
GET /health/check
```

Response:
```json
{
  "status": "healthy",
  "timestamp": "2024-04-03T10:30:00Z"
}
```

### Authentication

#### Register User
```http
POST /auth/register
Content-Type: application/json

{
  "email": "newuser@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "password": "SecurePass123!"
}
```

#### Login
```http
POST /auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "password123"
}
```

### Bank Accounts

#### List User Bank Accounts
```http
GET /bankaccounts/{userId}
Authorization: Bearer <token>
```

Query Parameters:
- `skip` (optional): Number of records to skip
- `take` (optional): Number of records to take

#### Add Bank Account
```http
POST /bankaccounts
Authorization: Bearer <token>
Content-Type: application/json

{
  "accountName": "Main Checking",
  "plaidToken": "public-token-from-plaid"
}
```

#### Sync Bank Account
```http
POST /bankaccounts/{accountId}/sync
Authorization: Bearer <token>
```

#### Get Account Details
```http
GET /bankaccounts/{accountId}
Authorization: Bearer <token>
```

### Transactions

#### Get User Transactions
```http
GET /transactions/user/{userId}
Authorization: Bearer <token>
```

Query Parameters:
- `startDate` (optional): ISO 8601 format (e.g., 2024-01-01)
- `endDate` (optional): ISO 8601 format
- `category` (optional): Filter by category
- `minAmount` (optional): Minimum transaction amount
- `maxAmount` (optional): Maximum transaction amount
- `skip` (optional): Pagination
- `take` (optional): Pagination

Response:
```json
[
  {
    "id": "guid",
    "description": "Spotify Monthly",
    "amount": -14.99,
    "transactionDate": "2024-04-03T10:30:00Z",
    "category": "Entertainment",
    "merchant": "Spotify",
    "status": "Posted"
  }
]
```

#### Get Transaction Details
```http
GET /transactions/{transactionId}
Authorization: Bearer <token>
```

#### Update Transaction Category
```http
PUT /transactions/{transactionId}
Authorization: Bearer <token>
Content-Type: application/json

{
  "category": "Subscriptions",
  "notes": "Monthly subscription"
}
```

### Budgets

#### Get User Budgets
```http
GET /budgets/user/{userId}
Authorization: Bearer <token>
```

Query Parameters:
- `activeOnly` (optional): true/false
- `skip` (optional): Pagination
- `take` (optional): Pagination

#### Create Budget
```http
POST /budgets
Authorization: Bearer <token>
Content-Type: application/json

{
  "category": "Entertainment",
  "limitAmount": 100.00,
  "frequency": "Monthly",
  "alertThreshold": 80.00
}
```

Response:
```json
{
  "id": "guid",
  "category": "Entertainment",
  "limitAmount": 100.00,
  "currentSpending": 45.50,
  "frequency": "Monthly",
  "isActive": true
}
```

#### Update Budget
```http
PUT /budgets/{budgetId}
Authorization: Bearer <token>
Content-Type: application/json

{
  "limitAmount": 150.00,
  "alertThreshold": 120.00
}
```

#### Delete Budget
```http
DELETE /budgets/{budgetId}
Authorization: Bearer <token>
```

### Insights

#### Get User Insights
```http
GET /insights/user/{userId}
Authorization: Bearer <token>
```

Query Parameters:
- `limit` (optional): Number of insights (default: 10)
- `type` (optional): Filter by insight type (Alert, Recommendation, Trend)
- `skip` (optional): Pagination
- `take` (optional): Pagination

Response:
```json
[
  {
    "id": "guid",
    "title": "Spending Surge Alert",
    "description": "Your restaurant spending is 45% above your monthly average",
    "category": "Dining",
    "amount": 285.50,
    "insightType": "Alert",
    "recommendedAction": "Review restaurant expenses and set a monthly dining budget"
  }
]
```

#### Generate New Insights
```http
POST /insights/generate
Authorization: Bearer <token>
```

Response:
```json
{
  "status": "success",
  "message": "Insights generated successfully"
}
```

## Error Responses

### 400 Bad Request
```json
{
  "error": "BadRequest",
  "message": "Invalid input parameters"
}
```

### 401 Unauthorized
```json
{
  "error": "Unauthorized",
  "message": "Invalid or expired token"
}
```

### 404 Not Found
```json
{
  "error": "NotFound",
  "message": "Resource not found"
}
```

### 422 Unprocessable Entity
```json
{
  "error": "ValidationError",
  "message": "Email is already registered"
}
```

### 500 Internal Server Error
```json
{
  "error": "InternalServerError",
  "message": "An unexpected error occurred"
}
```

## Rate Limiting

API endpoints are rate limited:
- **Authentication**: 5 requests per minute
- **Standard endpoints**: 100 requests per minute
- **Sync endpoints**: 10 requests per hour

Response headers:
```
X-RateLimit-Limit: 100
X-RateLimit-Remaining: 99
X-RateLimit-Reset: 1617532800
```

## Pagination

Use `skip` and `take` parameters:
```http
GET /transactions/user/{userId}?skip=0&take=20
```

Response includes metadata:
```json
{
  "data": [...],
  "pagination": {
    "skip": 0,
    "take": 20,
    "total": 150
  }
}
```

## Filtering & Sorting

### Transaction Filters
- By category: `?category=Entertainment`
- By amount range: `?minAmount=10&maxAmount=100`
- By date range: `?startDate=2024-01-01&endDate=2024-01-31`
- By merchant: `?merchant=Amazon`

### Sorting
- **Transactions**: By date (ascending/descending)
- **Budgets**: By spending percentage

## Webhook Events (Planned)

- `transaction.created` - New transaction synchronized
- `budget.threshold.exceeded` - Budget alert threshold reached
- `insight.generated` - New AI insight available

## SDK / Client Libraries

### JavaScript/TypeScript
```bash
npm install @autobudget/sdk
```

### .NET
```bash
dotnet add package AutoBudget.SDK
```

## Changelog

### v1.0.0 (Current)
- Initial API release
- Core endpoints for transactions, budgets, insights
- JWT authentication
- Rate limiting
- Swagger documentation

### v1.1.0 (Planned)
- Webhook support
- Advanced filtering
- Batch operations
- GraphQL endpoint
