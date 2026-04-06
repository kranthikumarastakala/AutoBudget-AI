# JWT Authentication - Quick Reference

## 🚀 Quick Start

```bash
# 1. Build
cd backend && dotnet build

# 2. Run API
cd src/AutoBudget.API && dotnet run

# 3. Open Swagger
# https://localhost:7259/swagger
```

---

## 📋 Authentication Workflow

### User Registration
```
Request: POST /api/auth/register
{
  "email": "user@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "password": "SecurePass123!",
  "confirmPassword": "SecurePass123!"
}

Response: 201 Created
{
  "success": true,
  "accessToken": "eyJ...",
  "refreshToken": "base64...",
  "user": { ... }
}
```

### User Login
```
Request: POST /api/auth/login
{
  "email": "user@example.com",
  "password": "SecurePass123!"
}

Response: 200 OK
{
  "success": true,
  "accessToken": "eyJ...",
  "refreshToken": "base64...",
  "user": { ... }
}
```

### Access Protected Endpoint
```
Request: GET /api/transactions
Authorization: Bearer eyJ...

Response: 200 OK
[{ "id": "...", "description": "...", ... }]
```

### Refresh Token
```
Request: POST /api/auth/refresh
{
  "refreshToken": "base64..."
}

Response: 200 OK
{
  "success": true,
  "accessToken": "eyJ... (NEW)",
  "refreshToken": "base64... (NEW)",
  "user": { ... }
}
```

### Logout
```
Request: POST /api/auth/logout
Authorization: Bearer eyJ...
{
  "refreshToken": "base64..."
}

Response: 200 OK
{
  "success": true,
  "message": "Logged out successfully"
}
```

---

## 🔐 Key Configuration

### appsettings.json
```json
"Jwt": {
  "SecretKey": "your-super-secret-key-minimum-32-chars",
  "Issuer": "AutoBudgetAI",
  "Audience": "AutoBudgetAIUsers",
  "AccessTokenExpirationMinutes": 60,
  "RefreshTokenExpirationDays": 7
}
```

**⚠️ CHANGE SECRET KEY BEFORE PRODUCTION!**

---

## 📁 Files Created/Modified

### New Files
- `AuthenticationService.cs` - Auth logic
- `JwtTokenService.cs` - Token management
- `AuthDtos.cs` - Data transfer objects
- `Migrations/AddRefreshTokenEntity.cs` - Database migration

### Modified Files
- `Entities.cs` - Added RefreshToken entity
- `Interfaces.cs` - Added auth interfaces
- `ApiControllers.cs` - Updated AuthController
- `Program.cs` - Added JWT middleware
- `AutoBudgetDbContext.cs` - Added RefreshToken DbSet
- `InfrastructureServiceCollectionExtensions.cs` - Registered services
- `appsettings.json` - Added JWT config
- `.csproj` files - Added dependencies

---

## 🔑 Token Claims

Every JWT contains:
```json
{
  "nameid": "user-id",
  "email": "user@example.com",
  "name": "John Doe",
  "FirstName": "John",
  "LastName": "Doe",
  "exp": 1717503534,
  "iss": "AutoBudgetAI",
  "aud": "AutoBudgetAIUsers"
}
```

Access in code:
```csharp
var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
var email = User.FindFirst(ClaimTypes.Email)?.Value;
```

---

## ✅ Using in Protected Endpoints

### Add [Authorize] Attribute
```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionsController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetTransactions()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        // Use userId to fetch user's transactions
    }
}
```

### Allow Anonymous (Auth Endpoints)
```csharp
[HttpPost("login")]
[AllowAnonymous]
public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
{
    // No auth required
}
```

---

## 🧪 Testing in Swagger

### 1. Authorize
- Click lock icon in Swagger UI
- Paste access token (without "Bearer")
- Click "Authorize"

### 2. Call Protected Endpoint
- Token automatically added to all requests
- Try: `GET /api/transactions`

### 3. Refresh Token
- Token expires in 60 minutes
- Use `POST /api/auth/refresh` with refresh token
- Get new access token

### 4. Logout
- Use `POST /api/auth/logout`
- Refresh token becomes invalid
- Must login again

---

## 🐛 Troubleshooting

| Issue | Solution |
|-------|----------|
| 401 Unauthorized | Check if token is expired / add token to header |
| Invalid token | Verify JWT secret key in appsettings.json |
| Token not validating | Ensure Issuer & Audience match config |
| Migration fails | Check SQL Server is running & connection string |
| BCrypt error | Verify password is not empty string |

---

## 🔒 Security Checklist

Before Production:
- [ ] Change JWT `SecretKey` (32+ random characters)
- [ ] Use HTTPS only
- [ ] Set `AccessTokenExpirationMinutes` to 15-60
- [ ] Set `RefreshTokenExpirationDays` appropriately
- [ ] Store refresh tokens in HttpOnly cookies
- [ ] Enable CORS for specific domains only
- [ ] Implement rate limiting on auth endpoints
- [ ] Monitor failed login attempts
- [ ] Log all auth events

---

## 📚 Dependencies

```xml
<PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
<PackageReference Include="System.IdentityModel.Tokens.Jwt" Version="7.0.0" />
<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.0" />
<PackageReference Include="Microsoft.IdentityModel.JsonWebTokens" Version="7.0.0" />
```

---

## 🎯 API Endpoints

```
POST   /api/auth/register           - Register user
POST   /api/auth/login              - Login user
POST   /api/auth/refresh            - Refresh token
POST   /api/auth/logout             - Logout user (revoke token)

GET    /api/transactions            - Protected endpoint
POST   /api/transactions            - Create transaction
GET    /api/transactions/{id}       - Get transaction
PUT    /api/transactions/{id}       - Update transaction
DELETE /api/transactions/{id}       - Delete transaction
```

---

## 💡 Password Requirements

✅ Minimum 8 characters
✅ Must match confirmation
✅ BCrypt hashed with salt
✅ Secure comparison

❌ No additional complexity requirements (can add if needed)

---

## 🔄 Token Lifecycle

```
1. Register/Login
   ├─ Create User
   ├─ Generate AccessToken (60 min validity)
   └─ Generate RefreshToken (7 days validity)

2. Use AccessToken
   ├─ Request with "Authorization: Bearer <token>"
   └─ Validated against expiration & secrets

3. On Expiration or Refresh
   ├─ Send RefreshToken to /api/auth/refresh
   ├─ Validate RefreshToken
   ├─ Generate NEW AccessToken
   ├─ Generate NEW RefreshToken
   └─ OLD RefreshToken revoked

4. Logout
   ├─ POST /api/auth/logout with RefreshToken
   ├─ Mark RefreshToken as revoked
   └─ Cannot use token anymore
```

---

## 📖 Documentation Files

1. **JWT_AUTH_IMPLEMENTATION.md** - Full implementation details
2. **TESTING_JWT_AUTH.md** - Step-by-step testing guide
3. **This file** - Quick reference

---

## 🔗 Useful Links

- JWT Standard: https://tools.ietf.org/html/rfc7519
- BCrypt: https://en.wikipedia.org/wiki/Bcrypt
- Decode JWTs: https://jwt.io
- ASP.NET Core Auth: https://learn.microsoft.com/en-us/aspnet/core/security/

---

## 📞 Common Questions

**Q: How long does token last?**
A: Access token: 60 minutes (configurable). Refresh token: 7 days (configurable).

**Q: Where's my secret key?**
A: In `appsettings.json` under `Jwt:SecretKey`. Change it before production!

**Q: Can I use a token forever?**
A: No, access tokens expire. Use refresh token to get a new one.

**Q: What if I lose my refresh token?**
A: Must login again to get new tokens.

**Q: Is password transmitted securely?**
A: Yes, only over HTTPS. Never sent back to client.

**Q: How secure is BCrypt?**
A: Very secure. Uses Blowfish cipher with salt and configurable work factor (12).

**Q: Can I change token expiration?**
A: Yes, in `appsettings.json`: `AccessTokenExpirationMinutes` and `RefreshTokenExpirationDays`.

---

**Last Updated: April 4, 2026**
**Version: 1.0 - Complete JWT Authentication**
