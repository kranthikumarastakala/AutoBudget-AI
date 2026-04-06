using AutoBudget.Core.DTOs;
using AutoBudget.Core.Entities;
using AutoBudget.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace AutoBudget.Infrastructure.Services;

/// <summary>
/// Spending prediction service to forecast when user will run out of money
/// </summary>
public class SpendingPredictionService : ISpendingPredictionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<SpendingPredictionService> _logger;

    public SpendingPredictionService(
        IUnitOfWork unitOfWork,
        ILogger<SpendingPredictionService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <summary>
    /// Predict how many days until user runs out of money based on spending history
    /// </summary>
    public async Task<SpendingPredictionDto> PredictMoneyRunOutAsync(
        Guid userId,
        Guid? bankAccountId = null,
        int daysToAnalyze = 30,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var now = DateTime.UtcNow;
            var startDate = now.AddDays(-daysToAnalyze);

            // Get transactions for the analysis period
            var transactionRepository = _unitOfWork.Repository<Transaction>();
            var allTransactions = await transactionRepository.FindAsync(
                t => t.UserId == userId
                    && t.TransactionDate >= startDate
                    && t.TransactionDate <= now
                    && !t.IsDeleted
                    && t.Amount < 0,  // Only negative transactions (spending)
                cancellationToken
            );

            // Filter by specific account if provided
            var transactions = bankAccountId.HasValue
                ? allTransactions.Where(t => t.BankAccountId == bankAccountId.Value).ToList()
                : allTransactions.ToList();

            // Calculate average daily spending
            decimal totalSpending = Math.Abs(transactions.Sum(t => t.Amount));
            int transactionCount = transactions.Count;
            
            // Get unique days with transactions
            var uniqueDays = transactions
                .Select(t => t.TransactionDate.Date)
                .Distinct()
                .Count();

            decimal averageDailySpending = uniqueDays > 0
                ? totalSpending / uniqueDays
                : 0;

            _logger.LogInformation(
                $"Spending analysis for user {userId}: " +
                $"Total spending: ${totalSpending}, " +
                $"Days with transactions: {uniqueDays}, " +
                $"Average daily: ${averageDailySpending}");

            // Get current balance from specified or all accounts
            decimal currentBalance = await GetCurrentBalanceAsync(userId, bankAccountId, cancellationToken);

            // Calculate days until money runs out
            int daysLeft = CalculateDaysUntilRunout(currentBalance, averageDailySpending);

            string message = GeneratePredictionMessage(daysLeft, currentBalance, averageDailySpending);

            return new SpendingPredictionDto
            {
                AverageDailySpending = averageDailySpending,
                CurrentBalance = currentBalance,
                DaysLeft = daysLeft,
                Message = message,
                TransactionsAnalyzed = transactionCount,
                DaysAnalyzed = uniqueDays
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error predicting spending for user {userId}: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Get current balance from bank account(s)
    /// </summary>
    private async Task<decimal> GetCurrentBalanceAsync(
        Guid userId,
        Guid? bankAccountId,
        CancellationToken cancellationToken)
    {
        var bankAccountRepository = _unitOfWork.Repository<BankAccount>();

        if (bankAccountId.HasValue)
        {
            // Get specific account
            var account = await bankAccountRepository.GetByIdAsync(bankAccountId.Value, cancellationToken);
            if (account?.UserId == userId && !account.IsDeleted)
                return account.Balance;
            return 0;
        }

        // Get sum of all active accounts
        var accounts = await bankAccountRepository.FindAsync(
            a => a.UserId == userId && a.IsActive && !a.IsDeleted,
            cancellationToken
        );

        return accounts.Sum(a => a.Balance);
    }

    /// <summary>
    /// Calculate days until money runs out
    /// </summary>
    private int CalculateDaysUntilRunout(decimal balance, decimal averageDailySpending)
    {
        if (balance <= 0)
            return 0;

        if (averageDailySpending <= 0)
            return int.MaxValue;  // No spending or insufficient data

        var daysLeft = (int)Math.Floor(balance / averageDailySpending);
        return Math.Max(0, daysLeft);
    }

    /// <summary>
    /// Generate user-friendly prediction message
    /// </summary>
    private string GeneratePredictionMessage(int daysLeft, decimal balance, decimal averageDailySpending)
    {
        if (balance <= 0)
            return "Your account balance is zero or negative. Please deposit funds immediately.";

        if (averageDailySpending <= 0)
            return "Insufficient spending data to make a prediction. Need at least one transaction.";

        if (daysLeft == 0)
            return "You will run out of money within the next 24 hours!";

        if (daysLeft == 1)
            return "You will run out of money in 1 day.";

        if (daysLeft <= 7)
            return $"You will run out of money in {daysLeft} days. Consider reducing spending.";

        if (daysLeft <= 30)
            return $"You will run out of money in {daysLeft} days.";

        if (daysLeft <= 90)
            return $"You will run out of money in approximately {daysLeft} days ({daysLeft / 30:F1} months).";

        return $"Your current spending rate suggests you have funds for {daysLeft / 30:F1} months.";
    }
}
