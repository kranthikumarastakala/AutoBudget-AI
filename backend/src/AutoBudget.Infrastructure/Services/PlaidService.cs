using AutoBudget.Core.DTOs;
using AutoBudget.Core.Entities;
using AutoBudget.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AutoBudget.Infrastructure.Services;

/// <summary>
/// Plaid API service implementation
/// </summary>
public class PlaidService : IPlaidService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<PlaidService> _logger;
    private readonly HttpClient _httpClient;
    private readonly string _plaidClientId;
    private readonly string _plaidSecret;
    private readonly string _plaidEnvironment;

    public PlaidService(IUnitOfWork unitOfWork, ILogger<PlaidService> logger, IConfiguration configuration, HttpClient httpClient)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _httpClient = httpClient;
        _plaidClientId = configuration["Plaid:ClientId"] ?? throw new InvalidOperationException("Plaid:ClientId not configured");
        _plaidSecret = configuration["Plaid:Secret"] ?? throw new InvalidOperationException("Plaid:Secret not configured");
        _plaidEnvironment = configuration["Plaid:Environment"] ?? "sandbox";
    }

    public async Task<PlaidLinkTokenDto> CreateLinkTokenAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation($"Creating Plaid link token for user: {userId}");

        try
        {
            var plaidUrl = $"https://{_plaidEnvironment}.plaid.com/link/token/create";
            
            var request = new
            {
                client_id = _plaidClientId,
                secret = _plaidSecret,
                user = new { client_user_id = userId.ToString() },
                client_name = "AutoBudget AI",
                language = "en",
                country_codes = new[] { "US" },
                products = new[] { "transactions", "auth" }
            };

            var response = await _httpClient.PostAsJsonAsync(plaidUrl, request, cancellationToken);
            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync(cancellationToken);
            var jsonNode = JsonNode.Parse(jsonContent);
            
            return new PlaidLinkTokenDto
            {
                LinkToken = jsonNode?["link_token"]?.GetValue<string>() ?? string.Empty,
                ExpiredAt = jsonNode?["expiration"]?.GetValue<string>() ?? string.Empty
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error creating Plaid link token for user: {userId}");
            throw;
        }
    }

    public async Task<PlaidExchangeResponseDto> ExchangeTokenAsync(Guid userId, ExchangePlaidTokenDto exchangeDto, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation($"Exchanging Plaid token for user: {userId}");

        try
        {
            var plaidUrl = $"https://{_plaidEnvironment}.plaid.com/item/public_token/exchange";
            
            var request = new
            {
                client_id = _plaidClientId,
                secret = _plaidSecret,
                public_token = exchangeDto.PublicToken
            };

            var response = await _httpClient.PostAsJsonAsync(plaidUrl, request, cancellationToken);
            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync(cancellationToken);
            var jsonNode = JsonNode.Parse(jsonContent);
            string accessToken = jsonNode?["access_token"]?.GetValue<string>() ?? throw new InvalidOperationException("Access token not returned from Plaid");

            // Create bank account with Plaid integration
            var bankAccountRepo = _unitOfWork.Repository<BankAccount>();
            
            var bankAccount = new BankAccount
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                AccountName = exchangeDto.AccountName,
                BankName = "Connected Bank",
                AccountNumber = exchangeDto.AccountId,
                Balance = 0, // Will be updated from Plaid API
                IsActive = true,
                PlaidAccessToken = accessToken,
                PlaidAccountId = exchangeDto.AccountId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await bankAccountRepo.AddAsync(bankAccount, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation($"Bank account created via Plaid for user: {userId}");

            return new PlaidExchangeResponseDto
            {
                Success = true,
                Message = "Bank account connected successfully!",
                Account = new BankAccountResponseDto
                {
                    Id = bankAccount.Id,
                    AccountName = bankAccount.AccountName,
                    AccountNumber = bankAccount.AccountNumber,
                    BankName = bankAccount.BankName,
                    Balance = bankAccount.Balance,
                    IsActive = bankAccount.IsActive,
                    CreatedAt = bankAccount.CreatedAt
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error exchanging Plaid token for user: {userId}");
            return new PlaidExchangeResponseDto
            {
                Success = false,
                Message = $"Failed to connect bank account: {ex.Message}"
            };
        }
    }
}
