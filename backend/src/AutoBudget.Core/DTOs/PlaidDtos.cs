namespace AutoBudget.Core.DTOs;

/// <summary>
/// Create Plaid link token request/response DTO
/// </summary>
public class PlaidLinkTokenDto
{
    public string LinkToken { get; set; } = null!;
    public string? ExpiredAt { get; set; }
}

/// <summary>
/// Exchange Plaid token request DTO
/// </summary>
public class ExchangePlaidTokenDto
{
    public string PublicToken { get; set; } = null!;
    public string AccountId { get; set; } = null!;
    public string AccountName { get; set; } = null!;
}

/// <summary>
/// Plaid account info DTO
/// </summary>
public class PlaidAccountDto
{
    public string AccountId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Type { get; set; } = null!;
    public decimal Balance { get; set; }
}

/// <summary>
/// Plaid exchange token response DTO
/// </summary>
public class PlaidExchangeResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public BankAccountResponseDto? Account { get; set; }
}
