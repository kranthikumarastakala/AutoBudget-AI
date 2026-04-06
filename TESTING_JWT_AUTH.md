# JWT Authentication Testing Guide

## Overview
This guide shows how to test the complete JWT authentication implementation using Swagger (Swagger UI).

## Prerequisites
- Backend running on `https://localhost:7259` (or your configured port)
- SQL Server with AutoBudgetDb database
- Swagger UI accessible at `/swagger`

## Step 1: Start the Backend Server

```bash
cd "c:\Users\dummy1\AutoBudget AI\backend\src\AutoBudget.API"
dotnet run
```

The API will start and Swagger will be available at: `https://localhost:7259/swagger`

## Step 2: Test User Registration

### Endpoint
`POST /api/auth/register`

### Request Body
```json
{
  "email": "john.doe@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "password": "SecurePassword123!",
  "confirmPassword": "SecurePassword123!"
}
```

### Expected Response (201 Created)
```json
{
  "success": true,
  "message": "User registered successfully",
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "base64encodedrefreshtoken...",
  "user": {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "email": "john.doe@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "emailConfirmed": false,
    "lastLoginAt": null,
    "createdAt": "2026-04-04T..."
  }
}
```

### Using Swagger
1. Open Swagger UI
2. Expand the `POST /api/auth/register` endpoint
3. Click "Try it out"
4. Enter the JSON request body
5. Click "Execute"
6. **Copy the `accessToken` and `refreshToken` for next steps**

## Step 3: Test User Login

### Endpoint
`POST /api/auth/login`

### Request Body
```json
{
  "email": "john.doe@example.com",
  "password": "SecurePassword123!"
}
```

### Expected Response (200 OK)
Same as registration response with new tokens generated.

### Using Swagger
1. Expand `POST /api/auth/login`
2. Click "Try it out"
3. Enter credentials
4. Click "Execute"
5. **Copy the new tokens**

## Step 4: Authenticate Protected Endpoints

### Method A: Using Swagger (Recommended)
1. Locate the lock icon (🔒) in the top-right corner of Swagger UI or next to endpoint names
2. Click the lock icon
3. In the modal, paste your **accessToken** (without "Bearer" prefix) in the "Value" field
4. Click "Authorize"
5. Now all subsequent requests will include the token automatically

### Method B: Manual Header
Add this header to any request:
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## Step 5: Test Protected Endpoints

Once authorized, test protected endpoints like:

### Example: Get User Transactions
`GET /api/transactions`

#### Expected Response (200 OK)
```json
[
  {
    "id": "550e8400-e29b-41d4-a716-446655440001",
    "userId": "550e8400-e29b-41d4-a716-446655440000",
    "description": "Grocery Store",
    "amount": -50.25,
    "transactionDate": "2026-04-04T10:30:00Z",
    ...
  }
]
```

### Without Token
Expected Response: **401 Unauthorized**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Unauthorized",
  "status": 401,
  "traceId": "..."
}
```

## Step 6: Test Token Refresh

### Endpoint
`POST /api/auth/refresh`

### Request Body
```json
{
  "refreshToken": "base64encodedrefreshtoken..."
}
```

### Expected Response (200 OK)
```json
{
  "success": true,
  "message": "Token refreshed successfully",
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "newbase64encodedrefreshtoken...",
  "user": { ... }
}
```

### Using Swagger
1. Click "Authorize" again
2. Paste the new **accessToken**
3. Click "Authorize"
4. Protected endpoints now use the refreshed token

## Step 7: Test Token Expiration

### Simulate Expired Access Token
1. Wait for the access token to expire (default: 60 minutes)
2. Try to call a protected endpoint
3. Expected: **401 Unauthorized**

### Workaround: Use Refresh Token
1. Get a new access token using the refresh token (Step 6)
2. Re-authorize in Swagger with the new token
3. Protected endpoints now work again

## Step 8: Test Logout (Token Revocation)

### Endpoint
`POST /api/auth/logout`

### Request Body
```json
{
  "refreshToken": "base64encodedrefreshtoken..."
}
```

### Expected Response (200 OK)
```json
{
  "success": true,
  "message": "Logged out successfully"
}
```

### After Logout
1. The refresh token cannot be used to get new access tokens
2. Expected response when trying to refresh: **401 Unauthorized**

## Step 9: Test Invalid Credentials

### Endpoint
`POST /api/auth/login`

### Request Body (Wrong Password)
```json
{
  "email": "john.doe@example.com",
  "password": "WrongPassword123!"
}
```

### Expected Response (401 Unauthorized)
```json
{
  "success": false,
  "message": "Invalid email or password",
  "accessToken": null,
  "refreshToken": null,
  "user": null
}
```

## Step 10: Test Validation Rules

### Weak Password
```json
{
  "email": "jane.doe@example.com",
  "firstName": "Jane",
  "lastName": "Doe",
  "password": "short",
  "confirmPassword": "short"
}
```

### Response
```json
{
  "success": false,
  "message": "Password must be at least 8 characters long"
}
```

### Mismatched Passwords
```json
{
  "password": "SecurePassword123!",
  "confirmPassword": "DifferentPassword123!"
}
```

### Response
```json
{
  "success": false,
  "message": "Passwords do not match"
}
```

### Duplicate Email
Try registering with the same email twice:

### Response
```json
{
  "success": false,
  "message": "User with this email already exists"
}
```

## Testing Checklist

- [ ] Register new user successfully
- [ ] Login with correct credentials
- [ ] Access protected endpoint with valid token
- [ ] Cannot access protected endpoint without token (401)
- [ ] Cannot access protected endpoint with invalid token (401)
- [ ] Refresh token generates new access token
- [ ] Cannot use revoked token
- [ ] Cannot login with wrong password
- [ ] Weak password validation works
- [ ] Password mismatch validation works
- [ ] Duplicate email validation works

## Configuration Files Modified

### appsettings.json
```json
{
  "Jwt": {
    "SecretKey": "your-super-secret-key-change-in-production-minimum-32-chars",
    "Issuer": "AutoBudgetAI",
    "Audience": "AutoBudgetAIUsers",
    "AccessTokenExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  }
}
```

**IMPORTANT**: Change `SecretKey` to a secure random string (minimum 32 characters) in production!

## JWT Token Structure

### Sample Decoded Access Token
```
Header:
{
  "alg": "HS256",
  "typ": "JWT"
}

Payload:
{
  "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier": "550e8400-e29b-41d4-a716-446655440000",
  "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress": "john.doe@example.com",
  "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name": "John Doe",
  "FirstName": "John",
  "LastName": "Doe",
  "exp": 1717503534,
  "iss": "AutoBudgetAI",
  "aud": "AutoBudgetAIUsers"
}

Signature: HMACSHA256(...)
```

## Troubleshooting

### 401 Unauthorized on Protected Endpoints
- [ ] Check if token is expired
- [ ] Verify token is properly formatted in Authorization header
- [ ] Ensure token starts with "Bearer " prefix
- [ ] Check if user is deleted in database

### Invalid Token Error
- [ ] Verify JWT Secret Key matches in appsettings.json
- [ ] Check if token was tampered with
- [ ] Ensure Issuer and Audience match configuration

### Cannot Create Migration
- [ ] Ensure SQL Server is running
- [ ] Check connection string in appsettings.json
- [ ] Verify AutoBudgetDb exists

### Password Validation Failures
- [ ] Passwords must be at least 8 characters
- [ ] Passwords must match exactly
- [ ] Confirm password in registration

## Endpoints Summary

| Method | Endpoint | Auth Required | Description |
|--------|----------|---------------|-------------|
| POST | `/api/auth/register` | No | Register new user |
| POST | `/api/auth/login` | No | User login |
| POST | `/api/auth/refresh` | No | Refresh access token |
| POST | `/api/auth/logout` | Yes | Revoke refresh token |
| GET | `/api/transactions` | Yes | Get user transactions |
| POST | `/api/transactions` | Yes | Create transaction |
| GET | `/api/transactions/{id}` | Yes | Get transaction by ID |
| PUT | `/api/transactions/{id}` | Yes | Update transaction |
| DELETE | `/api/transactions/{id}` | Yes | Delete transaction |

## Security Best Practices

1. **Always use HTTPS** - JWT tokens should only be transmitted over secure connections
2. **Store tokens securely** - In production, store refresh tokens in secure, httpOnly cookies
3. **Rotate secrets** - Regularly rotate JWT secret keys
4. **Token expiration** - Keep access token expiration short (15-60 minutes)
5. **Refresh token rotation** - Consider rotating refresh tokens on each use
6. **Validate claims** - Verify token claims on each request
7. **Revoke tokens** - Implement token revocation/blacklist for logout
