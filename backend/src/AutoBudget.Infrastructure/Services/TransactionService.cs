using AutoBudget.Core.DTOs;
using AutoBudget.Core.Entities;
using AutoBudget.Core.Interfaces;
using AutoBudget.Infrastructure.Repositories;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace AutoBudget.Infrastructure.Services;

/// <summary>
/// Transaction service implementation with CRUD operations and auto-categorization
/// </summary>
public class TransactionServiceImpl : ITransactionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITransactionRepository _transactionRepository;
    private readonly ITransactionCategorizationService _categorizationService;
    private readonly IMapper _mapper;
    private readonly ILogger<TransactionServiceImpl> _logger;

    public TransactionServiceImpl(
        IUnitOfWork unitOfWork,
        ITransactionRepository transactionRepository,
        ITransactionCategorizationService categorizationService,
        IMapper mapper,
        ILogger<TransactionServiceImpl> logger)
    {
        _unitOfWork = unitOfWork;
        _transactionRepository = transactionRepository;
        _categorizationService = categorizationService;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Create a new transaction with auto-categorization
    /// </summary>
    public async Task<object> CreateTransactionAsync(
        Guid userId,
        object createDto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var dto = createDto as CreateTransactionDto ?? throw new ArgumentException("Invalid DTO type");

            // Validate inputs
            ValidateCreateTransactionDto(dto);

            // Verify user owns the bank account
            var bankAccount = await _unitOfWork.Repository<BankAccount>()
                .GetByIdAsync(dto.BankAccountId, cancellationToken);

            if (bankAccount == null || bankAccount.UserId != userId)
                throw new UnauthorizedAccessException("User does not own this bank account");

            // Auto-categorize transaction based on merchant
            var categorizationResult = _categorizationService.CategorizeTransaction(
                dto.Merchant,
                dto.Category  // Use provided category as default if no rule matches
            );

            // Create transaction
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                BankAccountId = dto.BankAccountId,
                TransactionId = Guid.NewGuid().ToString(), // Generate internal transaction ID
                Description = dto.Description.Trim(),
                Amount = dto.Amount,
                TransactionDate = dto.TransactionDate,
                Category = categorizationResult.Category,  // Use auto-categorized result
                Merchant = dto.Merchant.Trim(),
                Status = dto.Status ?? "Posted",
                IsRecurring = dto.IsRecurring,
                Notes = dto.Notes?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            await _transactionRepository.AddAsync(transaction, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                $"Transaction created: {transaction.Id} for user: {userId} | " +
                $"Category: {transaction.Category}{(categorizationResult.WasAutoCategorized ? $" (auto-categorized, rule: {categorizationResult.MatchedRule})" : "")}");

            return _mapper.Map<TransactionDto>(transaction);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating transaction for user {userId}: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Get transaction by ID (with user authorization)
    /// </summary>
    public async Task<object?> GetTransactionByIdAsync(
        Guid transactionId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var transaction = await _transactionRepository.GetByIdWithUserCheckAsync(transactionId, userId, cancellationToken);
            
            if (transaction == null)
            {
                _logger.LogWarning($"Transaction {transactionId} not found or unauthorized for user {userId}");
                return null;
            }

            return _mapper.Map<TransactionDto>(transaction);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting transaction {transactionId}: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Get all transactions for a user with optional date filtering
    /// </summary>
    public async Task<IEnumerable<object>> GetUserTransactionsAsync(
        Guid userId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var transactions = await _transactionRepository.GetUserTransactionsAsync(userId, startDate, endDate, cancellationToken);
            return _mapper.Map<IEnumerable<TransactionListDto>>(transactions).Cast<object>();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting transactions for user {userId}: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Get all transactions for a specific bank account
    /// </summary>
    public async Task<IEnumerable<object>> GetAccountTransactionsAsync(
        Guid accountId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Verify user owns the account
            var bankAccount = await _unitOfWork.Repository<BankAccount>()
                .GetByIdAsync(accountId, cancellationToken);

            if (bankAccount == null || bankAccount.UserId != userId)
                throw new UnauthorizedAccessException("User does not own this bank account");

            var transactions = await _transactionRepository.GetAccountTransactionsAsync(accountId, cancellationToken);
            return _mapper.Map<IEnumerable<TransactionListDto>>(transactions).Cast<object>();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting transactions for account {accountId}: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Update transaction details
    /// </summary>
    public async Task<object> UpdateTransactionAsync(
        Guid transactionId,
        Guid userId,
        object updateDto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var dto = updateDto as UpdateTransactionDto ?? throw new ArgumentException("Invalid DTO type");

            // Get transaction with authorization check
            var transaction = await _transactionRepository.GetByIdWithUserCheckAsync(transactionId, userId, cancellationToken);

            if (transaction == null)
                throw new UnauthorizedAccessException("Transaction not found or not authorized");

            // Update only provided fields
            if (!string.IsNullOrEmpty(dto.Description))
                transaction.Description = dto.Description.Trim();

            if (!string.IsNullOrEmpty(dto.Category))
                transaction.Category = dto.Category.Trim();

            if (!string.IsNullOrEmpty(dto.Merchant))
                transaction.Merchant = dto.Merchant.Trim();

            if (!string.IsNullOrEmpty(dto.Status))
                transaction.Status = dto.Status.Trim();

            if (dto.IsRecurring.HasValue)
                transaction.IsRecurring = dto.IsRecurring.Value;

            if (dto.Notes != null)
                transaction.Notes = dto.Notes.Trim();

            transaction.UpdatedAt = DateTime.UtcNow;

            await _transactionRepository.UpdateAsync(transaction, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation($"Transaction updated: {transactionId} by user: {userId}");

            return _mapper.Map<TransactionDto>(transaction);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating transaction {transactionId}: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Delete a transaction (soft delete)
    /// </summary>
    public async Task<bool> DeleteTransactionAsync(
        Guid transactionId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var transaction = await _transactionRepository.GetByIdWithUserCheckAsync(transactionId, userId, cancellationToken);

            if (transaction == null)
                throw new UnauthorizedAccessException("Transaction not found or not authorized");

            // Soft delete
            transaction.IsDeleted = true;
            transaction.UpdatedAt = DateTime.UtcNow;

            await _transactionRepository.UpdateAsync(transaction, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation($"Transaction deleted: {transactionId} by user: {userId}");

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting transaction {transactionId}: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Sync transactions from external source (Plaid API integration point)
    /// </summary>
    public async Task<bool> SyncTransactionsAsync(
        Guid accountId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation($"Syncing transactions for account: {accountId}");
            // Implementation would integrate with Plaid API
            // For now, this is a placeholder
            return await Task.FromResult(true);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error syncing transactions for account {accountId}: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Validate CreateTransactionDto
    /// </summary>
    private void ValidateCreateTransactionDto(CreateTransactionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Description))
            throw new ArgumentException("Description is required");

        if (dto.Description.Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters");

        if (dto.Amount <= 0)
            throw new ArgumentException("Amount must be greater than 0");

        if (string.IsNullOrWhiteSpace(dto.Category))
            throw new ArgumentException("Category is required");

        if (dto.Category.Length > 100)
            throw new ArgumentException("Category cannot exceed 100 characters");

        if (string.IsNullOrWhiteSpace(dto.Merchant))
            throw new ArgumentException("Merchant is required");

        if (dto.Merchant.Length > 256)
            throw new ArgumentException("Merchant cannot exceed 256 characters");

        if (dto.TransactionDate > DateTime.UtcNow.AddDays(1))
            throw new ArgumentException("Transaction date cannot be in the future");

        if (dto.BankAccountId == Guid.Empty)
            throw new ArgumentException("Valid bank account ID is required");
    }
}
