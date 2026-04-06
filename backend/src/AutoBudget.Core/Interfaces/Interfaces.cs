namespace AutoBudget.Core.Interfaces;

/// <summary>
/// Generic repository interface
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> FindAsync(Func<T, bool> predicate, CancellationToken cancellationToken = default);
    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
    Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(T entity, CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Unit of work interface
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IRepository<T> Repository<T>() where T : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<bool> BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task<bool> CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task<bool> RollbackTransactionAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Authentication service interface
/// </summary>
public interface IAuthenticationService
{
    Task<DTOs.AuthResponseDto> RegisterAsync(DTOs.RegisterDto registerDto, CancellationToken cancellationToken = default);
    Task<DTOs.AuthResponseDto> LoginAsync(DTOs.LoginDto loginDto, CancellationToken cancellationToken = default);
    Task<DTOs.AuthResponseDto> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task<bool> RevokeTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task<DTOs.AuthResponseDto> InitiatePasswordResetAsync(string email, CancellationToken cancellationToken = default);
    Task<DTOs.AuthResponseDto> ResetPasswordAsync(DTOs.ResetPasswordDto resetDto, CancellationToken cancellationToken = default);
    Task<DTOs.AuthResponseDto> ConfirmEmailAsync(string email, string confirmationToken, CancellationToken cancellationToken = default);
    Task<DTOs.AuthResponseDto> SendEmailConfirmationAsync(Guid userId, CancellationToken cancellationToken = default);
    string GenerateAccessToken(Entities.User user);
    Task<string> GenerateRefreshTokenAsync(Guid userId, CancellationToken cancellationToken = default);
}

/// <summary>
/// JWT token service interface
/// </summary>
public interface IJwtTokenService
{
    string GenerateAccessToken(Entities.User user);
    Task<string> GenerateRefreshTokenAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Guid?> ValidateRefreshTokenAsync(string token, CancellationToken cancellationToken = default);
    Task RevokeRefreshTokenAsync(string token, string? reason = null, CancellationToken cancellationToken = default);
}

/// <summary>
/// User service interface
/// </summary>
public interface IUserService
{
    Task<Guid> RegisterUserAsync(string email, string firstName, string lastName, string password, CancellationToken cancellationToken = default);
    Task<bool> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default);
    Task<object?> GetUserAsync(Guid userId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Bank account service interface
/// </summary>
public interface IBankAccountService
{
    Task<Guid> AddBankAccountAsync(Guid userId, string accountName, string plaidToken, CancellationToken cancellationToken = default);
    Task<DTOs.BankAccountResponseDto> CreateBankAccountAsync(Guid userId, DTOs.CreateBankAccountDto createDto, CancellationToken cancellationToken = default);
    Task<List<object>> GetUserBankAccountsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> SyncBankAccountAsync(Guid accountId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Transaction service interface
/// </summary>
public interface ITransactionService
{
    Task<object> CreateTransactionAsync(Guid userId, object createDto, CancellationToken cancellationToken = default);
    Task<object?> GetTransactionByIdAsync(Guid transactionId, Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<object>> GetUserTransactionsAsync(Guid userId, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<object>> GetAccountTransactionsAsync(Guid accountId, Guid userId, CancellationToken cancellationToken = default);
    Task<object> UpdateTransactionAsync(Guid transactionId, Guid userId, object updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteTransactionAsync(Guid transactionId, Guid userId, CancellationToken cancellationToken = default);
    Task<bool> SyncTransactionsAsync(Guid accountId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Budget service interface
/// </summary>
public interface IBudgetService
{
    Task<Guid> CreateBudgetAsync(Guid userId, string category, decimal limitAmount, CancellationToken cancellationToken = default);
    Task<List<object>> GetUserBudgetsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> UpdateBudgetAsync(Guid budgetId, decimal newLimit, CancellationToken cancellationToken = default);
}

/// <summary>
/// AI insight service interface
/// </summary>
public interface IAiInsightService
{
    Task<string> GenerateInsightsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<List<object>> GetUserInsightsAsync(Guid userId, int? limit = 10, CancellationToken cancellationToken = default);
}

/// <summary>
/// Spending prediction service interface
/// </summary>
public interface ISpendingPredictionService
{
    /// <summary>
    /// Predict how many days until user runs out of money based on spending history
    /// </summary>
    Task<DTOs.SpendingPredictionDto> PredictMoneyRunOutAsync(Guid userId, Guid? bankAccountId = null, int daysToAnalyze = 30, CancellationToken cancellationToken = default);
}

/// <summary>
/// Plaid API service interface
/// </summary>
public interface IPlaidService
{
    Task<DTOs.PlaidLinkTokenDto> CreateLinkTokenAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<DTOs.PlaidExchangeResponseDto> ExchangeTokenAsync(Guid userId, DTOs.ExchangePlaidTokenDto exchangeDto, CancellationToken cancellationToken = default);
}

/// <summary>
/// Email service interface
/// </summary>
public interface IEmailService
{
    Task<bool> SendPasswordResetEmailAsync(string email, string resetToken, CancellationToken cancellationToken = default);
    Task<bool> SendEmailVerificationAsync(string email, string verificationCode, CancellationToken cancellationToken = default);
    Task<bool> SendGenericEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default);
}
