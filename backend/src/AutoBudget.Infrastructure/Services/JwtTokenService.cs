using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AutoBudget.Core.Entities;
using AutoBudget.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace AutoBudget.Infrastructure.Services;

/// <summary>
/// JWT token service implementation
/// </summary>
public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _configuration;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<JwtTokenService> _logger;

    public JwtTokenService(IConfiguration configuration, IUnitOfWork unitOfWork, ILogger<JwtTokenService> logger)
    {
        _configuration = configuration;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public string GenerateAccessToken(User user)
    {
        try
        {
            var secretKey = _configuration["Jwt:SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured");
            var issuer = _configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT Issuer not configured");
            var audience = _configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT Audience not configured");
            var expirationMinutes = int.Parse(_configuration["Jwt:AccessTokenExpirationMinutes"] ?? "60");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new Claim("FirstName", user.FirstName),
                new Claim("LastName", user.LastName),
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
                signingCredentials: credentials
            );

            var tokenHandler = new JwtSecurityTokenHandler();
            return tokenHandler.WriteToken(token);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error generating access token: {ex.Message}");
            throw;
        }
    }

    public async Task<string> GenerateRefreshTokenAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                var refreshToken = Convert.ToBase64String(randomNumber);

                var expirationDays = int.Parse(_configuration["Jwt:RefreshTokenExpirationDays"] ?? "7");
                var refreshTokenEntity = new RefreshToken
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Token = refreshToken,
                    ExpiresAt = DateTime.UtcNow.AddDays(expirationDays),
                    IsRevoked = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var repository = _unitOfWork.Repository<RefreshToken>();
                await repository.AddAsync(refreshTokenEntity, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogInformation($"Refresh token generated for user {userId}");
                return refreshToken;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error generating refresh token: {ex.Message}");
            throw;
        }
    }

    public async Task<Guid?> ValidateRefreshTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        try
        {
            var repository = _unitOfWork.Repository<RefreshToken>();
            var refreshTokens = await repository.FindAsync(
                rt => rt.Token == token && !rt.IsRevoked && rt.ExpiresAt > DateTime.UtcNow,
                cancellationToken
            );

            var refreshToken = refreshTokens.FirstOrDefault();
            if (refreshToken == null)
            {
                _logger.LogWarning($"Invalid or expired refresh token");
                return null;
            }

            return refreshToken.UserId;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error validating refresh token: {ex.Message}");
            return null;
        }
    }

    public async Task RevokeRefreshTokenAsync(string token, string? reason = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var repository = _unitOfWork.Repository<RefreshToken>();
            var refreshTokens = await repository.FindAsync(
                rt => rt.Token == token && !rt.IsRevoked,
                cancellationToken
            );

            var refreshToken = refreshTokens.FirstOrDefault();
            if (refreshToken != null)
            {
                refreshToken.IsRevoked = true;
                refreshToken.RevokedAt = DateTime.UtcNow;
                refreshToken.RevokeReason = reason;

                await repository.UpdateAsync(refreshToken, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogInformation($"Refresh token revoked for user {refreshToken.UserId}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error revoking refresh token: {ex.Message}");
            throw;
        }
    }
}
