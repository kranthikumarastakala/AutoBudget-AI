namespace AutoBudget.Core.Interfaces;

/// <summary>
/// Service for automatically categorizing transactions based on merchant
/// </summary>
public interface ITransactionCategorizationService
{
    /// <summary>
    /// Auto-categorize a transaction based on merchant name
    /// </summary>
    /// <param name="merchant">Merchant name</param>
    /// <param name="defaultCategory">Default category if no rule matches</param>
    /// <returns>Categorized result with category and confidence</returns>
    TransactionCategoryResult CategorizeTransaction(string merchant, string defaultCategory = "Other");
}

/// <summary>
/// Result of transaction categorization
/// </summary>
public class TransactionCategoryResult
{
    public string Category { get; set; } = null!;
    public bool WasAutoCategorized { get; set; }
    public string? MatchedRule { get; set; }
}
