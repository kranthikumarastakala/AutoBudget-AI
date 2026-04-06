namespace AutoBudget.Core.DTOs;

/// <summary>
/// DTO for creating a transaction
/// </summary>
public class CreateTransactionDto
{
    public Guid BankAccountId { get; set; }
    public string Description { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string Category { get; set; } = null!;
    public string Merchant { get; set; } = null!;
    public string Status { get; set; } = "Posted";
    public bool IsRecurring { get; set; } = false;
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for updating a transaction
/// </summary>
public class UpdateTransactionDto
{
    public string? Description { get; set; }
    public string? Category { get; set; }
    public string? Merchant { get; set; }
    public string? Status { get; set; }
    public bool? IsRecurring { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for transaction response
/// </summary>
public class TransactionDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid BankAccountId { get; set; }
    public string TransactionId { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string Category { get; set; } = null!;
    public string Merchant { get; set; } = null!;
    public string Status { get; set; } = null!;
    public bool IsRecurring { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// DTO for transaction list response
/// </summary>
public class TransactionListDto
{
    public Guid Id { get; set; }
    public string Description { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string Category { get; set; } = null!;
    public string Merchant { get; set; } = null!;
    public string Status { get; set; } = null!;
}
