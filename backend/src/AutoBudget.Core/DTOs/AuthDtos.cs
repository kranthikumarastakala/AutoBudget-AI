namespace AutoBudget.Core.DTOs;

/// <summary>
/// Register request DTO
/// </summary>
public class RegisterDto
{
    public string Email { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string ConfirmPassword { get; set; } = null!;
}

/// <summary>
/// Login request DTO
/// </summary>
public class LoginDto
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}

/// <summary>
/// Refresh token request DTO
/// </summary>
public class RefreshTokenRequestDto
{
    public string RefreshToken { get; set; } = null!;
}

/// <summary>
/// Authentication response DTO
/// </summary>
public class AuthResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public string? ResetToken { get; set; }
    public string? ConfirmationToken { get; set; }
    public UserDto? User { get; set; }
}

/// <summary>
/// User DTO (for responses)
/// </summary>
public class UserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public bool EmailConfirmed { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Spending prediction DTO
/// </summary>
public class SpendingPredictionDto
{
    public decimal AverageDailySpending { get; set; }
    public decimal CurrentBalance { get; set; }
    public int DaysLeft { get; set; }
    public string Message { get; set; } = null!;
    public int TransactionsAnalyzed { get; set; }
    public int DaysAnalyzed { get; set; }
}

/// <summary>
/// Forgot password request DTO
/// </summary>
public class ForgotPasswordDto
{
    public string Email { get; set; } = null!;
}

/// <summary>
/// Reset password request DTO
/// </summary>
public class ResetPasswordDto
{
    public string Email { get; set; } = null!;
    public string ResetToken { get; set; } = null!;
    public string NewPassword { get; set; } = null!;
    public string ConfirmPassword { get; set; } = null!;
}

/// <summary>
/// Email verification request DTO
/// </summary>
public class VerifyEmailDto
{
    public string Email { get; set; } = null!;
    public string VerificationCode { get; set; } = null!;
}

/// <summary>
/// Email verification response DTO
/// </summary>
public class EmailVerificationResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
}

/// <summary>
/// Resend verification email request DTO
/// </summary>
public class ResendVerificationEmailDto
{
    public string Email { get; set; } = null!;
}
