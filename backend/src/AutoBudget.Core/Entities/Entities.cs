namespace AutoBudget.Core.Entities;

/// <summary>
/// Base entity class with common properties
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}

/// <summary>
/// User entity
/// </summary>
public class User : BaseEntity
{
    public string Email { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public bool EmailConfirmed { get; set; }
    public string? EmailVerificationCode { get; set; }
    public DateTime? EmailVerificationCodeExpiry { get; set; }
    public string? EmailConfirmationToken { get; set; }
    public DateTime? EmailConfirmationTokenExpires { get; set; }
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpires { get; set; }
    public DateTime? LastLoginAt { get; set; }
    
    // Relationships
    public ICollection<BankAccount> BankAccounts { get; set; } = new List<BankAccount>();
    public ICollection<Budget> Budgets { get; set; } = new List<Budget>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}

/// <summary>
/// Bank account entity
/// </summary>
public class BankAccount : BaseEntity
{
    public Guid UserId { get; set; }
    public string AccountName { get; set; } = null!;
    public string AccountNumber { get; set; } = null!;
    public string RoutingNumber { get; set; } = null!;
    public string BankName { get; set; } = null!;
    public string AccountType { get; set; } = null!;
    public decimal Balance { get; set; }
    public string PlaidAccountId { get; set; } = null!;
    public string PlaidAccessToken { get; set; } = null!;
    public DateTime LastSyncedAt { get; set; }
    public bool IsActive { get; set; }
    
    // Relationships
    public User User { get; set; } = null!;
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

/// <summary>
/// Transaction entity
/// </summary>
public class Transaction : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid BankAccountId { get; set; }
    public string TransactionId { get; set; } = null!; // External transaction ID from bank
    public string Description { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string Category { get; set; } = null!;
    public string Merchant { get; set; } = null!;
    public string Status { get; set; } = null!; // Pending, Posted, etc.
    public bool IsRecurring { get; set; }
    public string? Notes { get; set; }
    
    // Relationships
    public User User { get; set; } = null!;
    public BankAccount BankAccount { get; set; } = null!;
}

/// <summary>
/// Budget entity
/// </summary>
public class Budget : BaseEntity
{
    public Guid UserId { get; set; }
    public string Category { get; set; } = null!;
    public decimal LimitAmount { get; set; }
    public decimal CurrentSpending { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Frequency { get; set; } = null!; // Monthly, Quarterly, Yearly
    public decimal AlertThreshold { get; set; }
    public bool IsActive { get; set; }
    
    // Relationships
    public User User { get; set; } = null!;
}

/// <summary>
/// Spending insight entity for AI-generated insights
/// </summary>
public class SpendingInsight : BaseEntity
{
    public Guid UserId { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Category { get; set; } = null!;
    public decimal Amount { get; set; }
    public string InsightType { get; set; } = null!; // Alert, Recommendation, Trend, etc.
    public bool IsActionable { get; set; }
    public string? RecommendedAction { get; set; }
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    
    // Relationships
    public User User { get; set; } = null!;
}

/// <summary>
/// Refresh token entity for JWT authentication
/// </summary>
public class RefreshToken : BaseEntity
{
    public Guid UserId { get; set; }
    public string Token { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? RevokeReason { get; set; }
    
    // Relationships
    public User User { get; set; } = null!;
}
