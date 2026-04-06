using AutoBudget.API.DTOs;
using AutoBudget.Core.DTOs;
using AutoBudget.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AutoBudget.API.Controllers;

/// <summary>
/// Health check controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    /// <summary>
    /// Health check endpoint
    /// </summary>
    [HttpGet("check")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult HealthCheck()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }
}

/// <summary>
/// Authentication controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthenticationService authenticationService, ILogger<AuthController> logger)
    {
        _authenticationService = authenticationService;
        _logger = logger;
    }

    /// <summary>
    /// Register a new user
    /// </summary>
    /// <param name="registerDto">Registration credentials</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Authentication response with JWT tokens</returns>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AutoBudget.Core.DTOs.AuthResponseDto>> Register(
        [FromBody] AutoBudget.Core.DTOs.RegisterDto registerDto,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authenticationService.RegisterAsync(registerDto, cancellationToken);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            _logger.LogInformation($"User registered: {registerDto.Email}");
            return CreatedAtAction(nameof(Register), result);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error registering user: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new AutoBudget.Core.DTOs.AuthResponseDto
            {
                Success = false,
                Message = "An error occurred during registration"
            });
        }
    }

    /// <summary>
    /// Authenticate user and get JWT tokens
    /// </summary>
    /// <param name="loginDto">Login credentials</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Authentication response with JWT tokens</returns>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AutoBudget.Core.DTOs.AuthResponseDto>> Login(
        [FromBody] AutoBudget.Core.DTOs.LoginDto loginDto,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authenticationService.LoginAsync(loginDto, cancellationToken);

            if (!result.Success)
            {
                return Unauthorized(result);
            }

            _logger.LogInformation($"User logged in: {loginDto.Email}");
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during login: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new AutoBudget.Core.DTOs.AuthResponseDto
            {
                Success = false,
                Message = "An error occurred during login"
            });
        }
    }

    /// <summary>
    /// Refresh the access token using a valid refresh token
    /// </summary>
    /// <param name="refreshTokenRequestDto">Refresh token request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>New JWT tokens</returns>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AutoBudget.Core.DTOs.AuthResponseDto>> RefreshToken(
        [FromBody] AutoBudget.Core.DTOs.RefreshTokenRequestDto refreshTokenRequestDto,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authenticationService.RefreshTokenAsync(
                refreshTokenRequestDto.RefreshToken,
                cancellationToken);

            if (!result.Success)
            {
                return Unauthorized(result);
            }

            _logger.LogInformation("Refresh token used successfully");
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error refreshing token: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new AutoBudget.Core.DTOs.AuthResponseDto
            {
                Success = false,
                Message = "An error occurred while refreshing the token"
            });
        }
    }

    /// <summary>
    /// Revoke the refresh token (logout)
    /// </summary>
    /// <param name="refreshTokenRequestDto">Refresh token to revoke</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Action result</returns>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<dynamic>> Logout(
        [FromBody] AutoBudget.Core.DTOs.RefreshTokenRequestDto refreshTokenRequestDto,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _authenticationService.RevokeTokenAsync(
                refreshTokenRequestDto.RefreshToken,
                cancellationToken);

            if (!result)
            {
                return BadRequest(new { success = false, message = "Error logging out" });
            }

            _logger.LogInformation("User logged out successfully");
            return Ok(new { success = true, message = "Logged out successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during logout: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                success = false,
                message = "An error occurred during logout"
            });
        }
    }

    /// <summary>
    /// Initiate password reset (forgot password)
    /// </summary>
    /// <param name="forgotPasswordDto">Forgot password request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Authentication response with reset token</returns>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AutoBudget.Core.DTOs.AuthResponseDto>> ForgotPassword(
        [FromBody] AutoBudget.Core.DTOs.ForgotPasswordDto forgotPasswordDto,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authenticationService.InitiatePasswordResetAsync(
                forgotPasswordDto.Email,
                cancellationToken);

            _logger.LogInformation($"Password reset initiated for email: {forgotPasswordDto.Email}");
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error during password reset initiation for email {forgotPasswordDto?.Email}: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new AutoBudget.Core.DTOs.AuthResponseDto
            {
                Success = false,
                Message = "An error occurred during password reset initiation"
            });
        }
    }

    /// <summary>
    /// Reset password using reset token
    /// </summary>
    /// <param name="resetPasswordDto">Reset password request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Authentication response</returns>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AutoBudget.Core.DTOs.AuthResponseDto>> ResetPassword(
        [FromBody] AutoBudget.Core.DTOs.ResetPasswordDto resetPasswordDto,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (resetPasswordDto.NewPassword != resetPasswordDto.ConfirmPassword)
            {
                return BadRequest(new AutoBudget.Core.DTOs.AuthResponseDto
                {
                    Success = false,
                    Message = "Passwords do not match"
                });
            }

            var result = await _authenticationService.ResetPasswordAsync(
                resetPasswordDto,
                cancellationToken);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            _logger.LogInformation($"Password reset successful for email: {resetPasswordDto.Email}");
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during password reset: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new AutoBudget.Core.DTOs.AuthResponseDto
            {
                Success = false,
                Message = "An error occurred during password reset"
            });
        }
    }

    /// <summary>
    /// Confirm email using verification token
    /// </summary>
    /// <param name="verifyEmailDto">Email verification request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Authentication response</returns>
    [HttpPost("confirm-email")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AutoBudget.Core.DTOs.AuthResponseDto>> ConfirmEmail(
        [FromBody] AutoBudget.Core.DTOs.VerifyEmailDto verifyEmailDto,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authenticationService.ConfirmEmailAsync(
                verifyEmailDto.Email,
                verifyEmailDto.VerificationCode,
                cancellationToken);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            _logger.LogInformation($"Email confirmed for: {verifyEmailDto.Email}");
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error confirming email: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new AutoBudget.Core.DTOs.AuthResponseDto
            {
                Success = false,
                Message = "An error occurred while confirming email"
            });
        }
    }

    /// <summary>
    /// Send email confirmation
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Authentication response</returns>
    [HttpPost("send-confirmation-email")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AutoBudget.Core.DTOs.AuthResponseDto>> SendConfirmationEmail(
        CancellationToken cancellationToken)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized(new AutoBudget.Core.DTOs.AuthResponseDto
                {
                    Success = false,
                    Message = "User not authenticated"
                });
            }

            var result = await _authenticationService.SendEmailConfirmationAsync(userId, cancellationToken);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            _logger.LogInformation($"Confirmation email sent for user: {userId}");
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error sending confirmation email: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new AutoBudget.Core.DTOs.AuthResponseDto
            {
                Success = false,
                Message = "An error occurred while sending confirmation email"
            });
        }
    }
}

/// <summary>
/// Bank accounts controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class BankAccountsController : ControllerBase
{
    private readonly IBankAccountService _bankAccountService;
    private readonly ILogger<BankAccountsController> _logger;

    public BankAccountsController(IBankAccountService bankAccountService, ILogger<BankAccountsController> logger)
    {
        _bankAccountService = bankAccountService;
        _logger = logger;
    }

    /// <summary>
    /// Get all bank accounts for user
    /// </summary>
    [HttpGet("{userId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBankAccounts(Guid userId, CancellationToken cancellationToken)
    {
        try
        {
            var accounts = await _bankAccountService.GetUserBankAccountsAsync(userId, cancellationToken);
            return Ok(accounts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching bank accounts");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Create a new bank account
    /// </summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateBankAccount(
        [FromBody] AutoBudget.Core.DTOs.CreateBankAccountDto createDto,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userIdClaim = User.FindFirst("sub")?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            var result = await _bankAccountService.CreateBankAccountAsync(userId, createDto, cancellationToken);
            _logger.LogInformation($"Bank account created: {result.Id}");
            return CreatedAtAction(nameof(CreateBankAccount), new { id = result.Id }, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating bank account");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Failed to create bank account", details = ex.Message });
        }
    }

    /// <summary>
    /// Sync bank account transactions
    /// </summary>
    [HttpPost("{accountId}/sync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SyncBankAccount(Guid accountId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _bankAccountService.SyncBankAccountAsync(accountId, cancellationToken);
            return Ok(new { success = result, message = "Bank account synced successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing bank account");
            return BadRequest(new { error = ex.Message });
        }
    }
}

/// <summary>
/// Transactions controller with full CRUD operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;
    private readonly ILogger<TransactionsController> _logger;

    public TransactionsController(ITransactionService transactionService, ILogger<TransactionsController> logger)
    {
        _transactionService = transactionService;
        _logger = logger;
    }

    /// <summary>
    /// Get current user ID from JWT claims
    /// </summary>
    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("User ID not found in token");
        }
        return userId;
    }

    /// <summary>
    /// Create a new transaction
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionDto createDto, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetUserId();
            var result = await _transactionService.CreateTransactionAsync(userId, createDto, cancellationToken);

            _logger.LogInformation($"Transaction created successfully for user {userId}");
            return CreatedAtAction(nameof(GetTransaction), new { id = ((Core.DTOs.TransactionDto)result).Id }, result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning($"Validation error: {ex.Message}");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating transaction: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Failed to create transaction" });
        }
    }

    /// <summary>
    /// Get transaction by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetTransaction(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var userId = GetUserId();
            var result = await _transactionService.GetTransactionByIdAsync(id, userId, cancellationToken);

            if (result == null)
            {
                _logger.LogWarning($"Transaction {id} not found");
                return NotFound(new { error = "Transaction not found" });
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting transaction: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Failed to retrieve transaction" });
        }
    }

    /// <summary>
    /// Get all transactions for the current user
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetUserTransactions([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, CancellationToken cancellationToken)
    {
        try
        {
            var userId = GetUserId();
            var result = await _transactionService.GetUserTransactionsAsync(userId, startDate, endDate, cancellationToken);

            _logger.LogInformation($"Retrieved transactions for user {userId}");
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving transactions: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Failed to retrieve transactions" });
        }
    }

    /// <summary>
    /// Get transactions for a specific bank account
    /// </summary>
    [HttpGet("account/{accountId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAccountTransactions(Guid accountId, CancellationToken cancellationToken)
    {
        try
        {
            var userId = GetUserId();
            var result = await _transactionService.GetAccountTransactionsAsync(accountId, userId, cancellationToken);

            _logger.LogInformation($"Retrieved transactions for account {accountId}");
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning($"Unauthorized: {ex.Message}");
            return Unauthorized(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving account transactions: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Failed to retrieve transactions" });
        }
    }

    /// <summary>
    /// Update a transaction
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTransaction(Guid id, [FromBody] UpdateTransactionDto updateDto, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetUserId();
            var result = await _transactionService.UpdateTransactionAsync(id, userId, updateDto, cancellationToken);

            _logger.LogInformation($"Transaction {id} updated successfully");
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning($"Validation error: {ex.Message}");
            return BadRequest(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning($"Unauthorized: {ex.Message}");
            return Unauthorized(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating transaction: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Failed to update transaction" });
        }
    }

    /// <summary>
    /// Delete a transaction (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTransaction(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var userId = GetUserId();
            var result = await _transactionService.DeleteTransactionAsync(id, userId, cancellationToken);

            if (!result)
            {
                _logger.LogWarning($"Failed to delete transaction {id}");
                return NotFound(new { error = "Transaction not found" });
            }

            _logger.LogInformation($"Transaction {id} deleted successfully");
            return NoContent();
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning($"Unauthorized: {ex.Message}");
            return Unauthorized(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting transaction: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Failed to delete transaction" });
        }
    }
}

/// <summary>
/// Budgets controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class BudgetsController : ControllerBase
{
    private readonly IBudgetService _budgetService;
    private readonly ILogger<BudgetsController> _logger;

    public BudgetsController(IBudgetService budgetService, ILogger<BudgetsController> logger)
    {
        _budgetService = budgetService;
        _logger = logger;
    }

    /// <summary>
    /// Get user budgets
    /// </summary>
    [HttpGet("user/{userId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUserBudgets(Guid userId, CancellationToken cancellationToken)
    {
        try
        {
            var budgets = await _budgetService.GetUserBudgetsAsync(userId, cancellationToken);
            return Ok(budgets);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching budgets");
            return BadRequest(new { error = ex.Message });
        }
    }
}

/// <summary>
/// Insights controller for spending analysis and predictions
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InsightsController : ControllerBase
{
    private readonly IAiInsightService _insightService;
    private readonly ISpendingPredictionService _predictionService;
    private readonly ILogger<InsightsController> _logger;

    public InsightsController(
        IAiInsightService insightService,
        ISpendingPredictionService predictionService,
        ILogger<InsightsController> logger)
    {
        _insightService = insightService;
        _predictionService = predictionService;
        _logger = logger;
    }

    /// <summary>
    /// Get user insights
    /// </summary>
    [HttpGet("user/{userId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetUserInsights(Guid userId, [FromQuery] int? limit = 10, CancellationToken cancellationToken = default)
    {
        try
        {
            // Verify user is authenticated and requesting their own insights
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var authenticatedUserId) || authenticatedUserId != userId)
            {
                _logger.LogWarning($"Unauthorized insight request from user {userIdClaim} for user {userId}");
                return Unauthorized(new { error = "You can only view your own insights" });
            }

            var insights = await _insightService.GetUserInsightsAsync(userId, limit, cancellationToken);
            return Ok(insights);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching insights");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Predict when user will run out of money based on spending history
    /// </summary>
    /// <param name="daysToAnalyze">Number of days of history to analyze (default: 30)</param>
    /// <param name="bankAccountId">Optional: analyze specific bank account</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Spending prediction with message</returns>
    [HttpGet("prediction")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AutoBudget.Core.DTOs.SpendingPredictionDto>> GetSpendingPrediction(
        [FromQuery] int daysToAnalyze = 30,
        [FromQuery] Guid? bankAccountId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Get authenticated user ID from claims
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                _logger.LogWarning("Prediction request with invalid user ID claim");
                return Unauthorized(new { error = "User ID not found in token" });
            }

            // Validate input
            if (daysToAnalyze < 1 || daysToAnalyze > 365)
            {
                return BadRequest(new { error = "Days to analyze must be between 1 and 365" });
            }

            _logger.LogInformation($"Generating spending prediction for user {userId}, days to analyze: {daysToAnalyze}");

            var prediction = await _predictionService.PredictMoneyRunOutAsync(
                userId,
                bankAccountId,
                daysToAnalyze,
                cancellationToken);

            return Ok(prediction);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error generating spending prediction: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Failed to generate prediction" });
        }
    }
}

/// <summary>
/// Plaid integration controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PlaidController : ControllerBase
{
    private readonly IPlaidService _plaidService;
    private readonly ILogger<PlaidController> _logger;

    public PlaidController(IPlaidService plaidService, ILogger<PlaidController> logger)
    {
        _plaidService = plaidService;
        _logger = logger;
    }

    /// <summary>
    /// Create a Plaid link token for the user
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Plaid link token</returns>
    [HttpPost("create-link-token")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PlaidLinkTokenDto>> CreateLinkToken(CancellationToken cancellationToken)
    {
        try
        {
            var userIdClaim = User.FindFirst("sub")?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                _logger.LogWarning("Invalid user ID in token");
                return Unauthorized(new { error = "Invalid user ID" });
            }

            var linkToken = await _plaidService.CreateLinkTokenAsync(userId, cancellationToken);
            _logger.LogInformation($"Link token created for user: {userId}");
            return Ok(linkToken);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError($"Configuration error: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Plaid configuration error" });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating link token: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Failed to create link token" });
        }
    }

    /// <summary>
    /// Exchange Plaid public token for access token and create bank account
    /// </summary>
    /// <param name="exchangeDto">Exchange token request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Bank account details</returns>
    [HttpPost("exchange-token")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PlaidExchangeResponseDto>> ExchangeToken(
        [FromBody] ExchangePlaidTokenDto exchangeDto,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userIdClaim = User.FindFirst("sub")?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                _logger.LogWarning("Invalid user ID in token");
                return Unauthorized(new { error = "Invalid user ID" });
            }

            var result = await _plaidService.ExchangeTokenAsync(userId, exchangeDto, cancellationToken);
            _logger.LogInformation($"Token exchanged successfully for user: {userId}");
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning($"Validation error: {ex.Message}");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error exchanging token: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Failed to exchange token" });
        }
    }
}
