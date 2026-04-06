using AutoBudget.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AutoBudget.Infrastructure.Services;

/// <summary>
/// Transaction categorization service with configurable merchant rules
/// </summary>
public class TransactionCategorizationService : ITransactionCategorizationService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<TransactionCategorizationService> _logger;
    private readonly Dictionary<string, string[]> _merchantRules;

    public TransactionCategorizationService(
        IConfiguration configuration,
        ILogger<TransactionCategorizationService> logger)
    {
        _configuration = configuration;
        _logger = logger;
        _merchantRules = InitializeRules();
    }

    /// <summary>
    /// Auto-categorize transaction based on merchant name
    /// </summary>
    public TransactionCategoryResult CategorizeTransaction(string merchant, string defaultCategory = "Other")
    {
        if (string.IsNullOrWhiteSpace(merchant))
        {
            return new TransactionCategoryResult
            {
                Category = defaultCategory,
                WasAutoCategorized = false,
                MatchedRule = null
            };
        }

        var merchantLower = merchant.ToLowerInvariant();

        // Check each category and its merchant patterns
        foreach (var rule in _merchantRules)
        {
            var category = rule.Key;
            var merchants = rule.Value;

            // Check if merchant matches any pattern for this category
            foreach (var merchantPattern in merchants)
            {
                if (merchantLower.Contains(merchantPattern.ToLowerInvariant()))
                {
                    _logger.LogDebug($"Auto-categorized merchant '{merchant}' to '{category}' (matched pattern: '{merchantPattern}')");
                    return new TransactionCategoryResult
                    {
                        Category = category,
                        WasAutoCategorized = true,
                        MatchedRule = merchantPattern
                    };
                }
            }
        }

        // No match found, use default
        _logger.LogDebug($"No categorization rule found for merchant '{merchant}', using default '{defaultCategory}'");
        return new TransactionCategoryResult
        {
            Category = defaultCategory,
            WasAutoCategorized = false,
            MatchedRule = null
        };
    }

    /// <summary>
    /// Initialize categorization rules from configuration
    /// Supports both appsettings.json and programmatic configuration
    /// </summary>
    private Dictionary<string, string[]> InitializeRules()
    {
        var rules = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        // Load from appsettings.json configuration
        var categorizationConfig = _configuration.GetSection("TransactionCategorization");
        
        if (categorizationConfig.Exists())
        {
            foreach (var section in categorizationConfig.GetChildren())
            {
                var category = section.Key;
                var merchants = section.GetChildren()
                    .Where(x => !string.IsNullOrWhiteSpace(x.Value))
                    .Select(x => x.Value!)
                    .ToArray();

                if (merchants.Length > 0)
                {
                    rules[category] = merchants;
                    _logger.LogDebug($"Loaded {merchants.Length} merchant patterns for category '{category}'");
                }
            }
        }

        // If no config found, use default rules
        if (rules.Count == 0)
        {
            rules = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                { "Transport", new[] { "uber", "lyft", "taxi", "transit", "metro", "bus", "train", "parking" } },
                { "Groceries", new[] { "walmart", "costco", "kroger", "safeway", "whole foods", "trader joe's", "whole foods market", "grocery", "supermarket" } },
                { "Food", new[] { "starbucks", "mcdonald", "burger king", "subway", "taco bell", "pizza hut", "domino", "chipotle", "restaurant", "cafe", "coffee", "lunch", "dinner", "breakfast" } },
                { "Entertainment", new[] { "netflix", "spotify", "hulu", "disney+", "cinema", "movie", "theater", "game", "steam", "playstation", "xbox", "concert", "ticketmaster" } },
                { "Utilities", new[] { "electric", "power", "water", "gas", "internet", "phone", "mobile", "telecom" } },
                { "Healthcare", new[] { "pharmacy", "doctor", "hospital", "clinic", "medical", "dental", "health", "medicine", "cvs", "walgreens" } },
                { "Shopping", new[] { "amazon", "ebay", "target", "kohl's", "ross", "mall", "retail", "store", "shop" } }
            };

            _logger.LogInformation("Using default merchant categorization rules");
        }

        return rules;
    }
}
