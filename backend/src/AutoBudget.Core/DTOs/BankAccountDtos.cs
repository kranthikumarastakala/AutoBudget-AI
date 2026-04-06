namespace AutoBudget.Core.DTOs;

/// <summary>
/// Create bank account request DTO
/// </summary>
public class CreateBankAccountDto
{
    public string AccountName { get; set; } = null!;
    public string BankName { get; set; } = null!;
    public string AccountNumber { get; set; } = null!;
    public decimal InitialBalance { get; set; }
}

/// <summary>
/// Bank account response DTO
/// </summary>
public class BankAccountResponseDto
{
    public Guid Id { get; set; }
    public string AccountName { get; set; } = null!;
    public string AccountNumber { get; set; } = null!;
    public string BankName { get; set; } = null!;
    public decimal Balance { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
