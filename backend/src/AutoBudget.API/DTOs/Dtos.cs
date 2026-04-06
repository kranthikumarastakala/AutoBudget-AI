namespace AutoBudget.API.DTOs;

using GlobalUsings = AutoBudget.Core.DTOs;

// Transaction DTOs are now in AutoBudget.Core.DTOs namespace
// Import them from there: using AutoBudget.Core.DTOs;

/// <summary>
/// DTO for user registration
/// </summary>
public class RegisterUserDto
{
    public string Email { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Password { get; set; } = null!;
}

/// <summary>
/// DTO for user login
/// </summary>
public class LoginDto
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}

/// <summary>
/// DTO for authentication response
/// </summary>
public class AuthResponseDto
{
    public string Token { get; set; } = null!;
    public string RefreshToken { get; set; } = null!;
    public int ExpiresIn { get; set; }
}

/// <summary>
/// DTO for user response
/// </summary>
public class UserResponseDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime LastLoginAt { get; set; }
}

/// <summary>
/// DTO for bank account
/// </summary>
public class BankAccountDto
{
    public Guid Id { get; set; }
    public string AccountName { get; set; } = null!;
    public string AccountNumber { get; set; } = null!;
    public string BankName { get; set; } = null!;
    public decimal Balance { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO for transaction
/// </summary>
public class TransactionDto
{
    public Guid Id { get; set; }
    public string Description { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string Category { get; set; } = null!;
    public string Merchant { get; set; } = null!;
    public string Status { get; set; } = null!;
}

/// <summary>
/// DTO for budget
/// </summary>
public class BudgetDto
{
    public Guid Id { get; set; }
    public string Category { get; set; } = null!;
    public decimal LimitAmount { get; set; }
    public decimal CurrentSpending { get; set; }
    public string Frequency { get; set; } = null!;
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO for spending insight
/// </summary>
public class SpendingInsightDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Category { get; set; } = null!;
    public decimal Amount { get; set; }
    public string InsightType { get; set; } = null!;
    public string? RecommendedAction { get; set; }
}
