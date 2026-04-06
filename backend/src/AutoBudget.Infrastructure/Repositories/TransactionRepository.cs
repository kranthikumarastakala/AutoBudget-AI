using AutoBudget.Core.Entities;
using AutoBudget.Core.Interfaces;
using AutoBudget.Data;
using Microsoft.EntityFrameworkCore;

namespace AutoBudget.Infrastructure.Repositories;

/// <summary>
/// Transaction repository with specialized query methods
/// </summary>
public interface ITransactionRepository : IRepository<Transaction>
{
    Task<IEnumerable<Transaction>> GetUserTransactionsAsync(Guid userId, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<Transaction>> GetAccountTransactionsAsync(Guid accountId, CancellationToken cancellationToken = default);
    Task<Transaction?> GetByIdWithUserCheckAsync(Guid transactionId, Guid userId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Transaction repository implementation
/// </summary>
public class TransactionRepository : GenericRepository<Transaction>, ITransactionRepository
{
    public TransactionRepository(AutoBudgetDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Get all transactions for a user, optionally filtered by date range
    /// </summary>
    public async Task<IEnumerable<Transaction>> GetUserTransactionsAsync(
        Guid userId, 
        DateTime? startDate = null, 
        DateTime? endDate = null, 
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(t => t.UserId == userId && !t.IsDeleted);

        if (startDate.HasValue)
            query = query.Where(t => t.TransactionDate >= startDate);

        if (endDate.HasValue)
            query = query.Where(t => t.TransactionDate <= endDate);

        return await query
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Get all transactions for a specific bank account
    /// </summary>
    public async Task<IEnumerable<Transaction>> GetAccountTransactionsAsync(
        Guid accountId, 
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(t => t.BankAccountId == accountId && !t.IsDeleted)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Get transaction by ID and verify it belongs to the user
    /// </summary>
    public async Task<Transaction?> GetByIdWithUserCheckAsync(
        Guid transactionId, 
        Guid userId, 
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(t => t.Id == transactionId && t.UserId == userId && !t.IsDeleted, cancellationToken);
    }
}
