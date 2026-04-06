using AutoBudget.Core.DTOs;
using AutoBudget.Core.Entities;
using AutoBudget.Core.Interfaces;
using BCrypt.Net;
using Microsoft.Extensions.Logging;

namespace AutoBudget.Infrastructure.Services;

/// <summary>
/// Authentication service implementation
/// </summary>
public class AuthenticationService : IAuthenticationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ILogger<AuthenticationService> _logger;

    public AuthenticationService(
        IUnitOfWork unitOfWork,
        IJwtTokenService jwtTokenService,
        ILogger<AuthenticationService> logger)
    {
        _unitOfWork = unitOfWork;
        _jwtTokenService = jwtTokenService;
        _logger = logger;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto, CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(registerDto.Email) || string.IsNullOrWhiteSpace(registerDto.Password))
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Email and password are required"
                };
            }

            if (registerDto.Password != registerDto.ConfirmPassword)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Passwords do not match"
                };
            }

            if (registerDto.Password.Length < 8)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Password must be at least 8 characters long"
                };
            }

            // Check if user already exists
            var userRepository = _unitOfWork.Repository<User>();
            var existingUsers = await userRepository.FindAsync(u => u.Email == registerDto.Email, cancellationToken);
            if (existingUsers.Any())
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "User with this email already exists"
                };
            }

            // Hash password
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password, workFactor: 12);

            // Create user
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = registerDto.Email,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                PasswordHash = passwordHash,
                EmailConfirmed = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await userRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Generate tokens
            var accessToken = _jwtTokenService.GenerateAccessToken(user);
            var refreshToken = await _jwtTokenService.GenerateRefreshTokenAsync(user.Id, cancellationToken);

            _logger.LogInformation($"User registered successfully: {registerDto.Email}");

            return new AuthResponseDto
            {
                Success = true,
                Message = "User registered successfully",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                User = new UserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    EmailConfirmed = user.EmailConfirmed,
                    CreatedAt = user.CreatedAt
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during registration: {ex.Message}");
            return new AuthResponseDto
            {
                Success = false,
                Message = "An error occurred during registration"
            };
        }
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(loginDto.Email) || string.IsNullOrWhiteSpace(loginDto.Password))
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Email and password are required"
                };
            }

            // Find user
            var userRepository = _unitOfWork.Repository<User>();
            var users = await userRepository.FindAsync(u => u.Email == loginDto.Email && !u.IsDeleted, cancellationToken);
            var user = users.FirstOrDefault();

            if (user == null)
            {
                _logger.LogWarning($"Login attempt for non-existent user: {loginDto.Email}");
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid email or password"
                };
            }

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                _logger.LogWarning($"Failed login attempt for user: {loginDto.Email}");
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid email or password"
                };
            }

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await userRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Generate tokens
            var accessToken = _jwtTokenService.GenerateAccessToken(user);
            var refreshToken = await _jwtTokenService.GenerateRefreshTokenAsync(user.Id, cancellationToken);

            _logger.LogInformation($"User logged in successfully: {loginDto.Email}");

            return new AuthResponseDto
            {
                Success = true,
                Message = "Login successful",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                User = new UserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    EmailConfirmed = user.EmailConfirmed,
                    LastLoginAt = user.LastLoginAt,
                    CreatedAt = user.CreatedAt
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during login: {ex.Message}");
            return new AuthResponseDto
            {
                Success = false,
                Message = "An error occurred during login"
            };
        }
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Refresh token is required"
                };
            }

            // Validate refresh token
            var userId = await _jwtTokenService.ValidateRefreshTokenAsync(refreshToken, cancellationToken);
            if (userId == null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid or expired refresh token"
                };
            }

            // Get user
            var userRepository = _unitOfWork.Repository<User>();
            var user = await userRepository.GetByIdAsync(userId.Value, cancellationToken);

            if (user == null || user.IsDeleted)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "User not found"
                };
            }

            // Generate new tokens
            var newAccessToken = _jwtTokenService.GenerateAccessToken(user);
            var newRefreshToken = await _jwtTokenService.GenerateRefreshTokenAsync(user.Id, cancellationToken);

            // Revoke old refresh token
            await _jwtTokenService.RevokeRefreshTokenAsync(refreshToken, "Replaced by new token", cancellationToken);

            _logger.LogInformation($"Token refreshed for user: {user.Email}");

            return new AuthResponseDto
            {
                Success = true,
                Message = "Token refreshed successfully",
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                User = new UserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    EmailConfirmed = user.EmailConfirmed,
                    LastLoginAt = user.LastLoginAt,
                    CreatedAt = user.CreatedAt
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during token refresh: {ex.Message}");
            return new AuthResponseDto
            {
                Success = false,
                Message = "An error occurred while refreshing the token"
            };
        }
    }

    public async Task<bool> RevokeTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        try
        {
            await _jwtTokenService.RevokeRefreshTokenAsync(refreshToken, "User logout", cancellationToken);
            _logger.LogInformation("Refresh token revoked");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error revoking token: {ex.Message}");
            return false;
        }
    }

    public string GenerateAccessToken(User user)
    {
        return _jwtTokenService.GenerateAccessToken(user);
    }

    public async Task<string> GenerateRefreshTokenAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _jwtTokenService.GenerateRefreshTokenAsync(userId, cancellationToken);
    }

    public async Task<AuthResponseDto> InitiatePasswordResetAsync(string email, CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(email))
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Email is required"
                };
            }

            // Find user by email
            var userRepository = _unitOfWork.Repository<User>();
            var users = await userRepository.FindAsync(u => u.Email == email && !u.IsDeleted, cancellationToken);
            var user = users.FirstOrDefault();

            if (user == null)
            {
                // Don't reveal whether email exists for security
                _logger.LogInformation($"Password reset initiated for non-existent email: {email}");
                return new AuthResponseDto
                {
                    Success = true,
                    Message = "If this email exists in our system, you will receive password reset instructions"
                };
            }

            // Generate password reset token using crypto-safe method
            byte[] tokenBytes = new byte[32];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(tokenBytes);
            }
            var resetToken = Convert.ToBase64String(tokenBytes);

            // Update user with reset token
            user.PasswordResetToken = resetToken;
            user.PasswordResetTokenExpires = DateTime.UtcNow.AddHours(24);
            user.UpdatedAt = DateTime.UtcNow;

            await userRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation($"Password reset initiated for user: {email}");

            return new AuthResponseDto
            {
                Success = true,
                Message = "If this email exists in our system, you will receive password reset instructions",
                ResetToken = resetToken // In production, this would be sent via email only
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error initiating password reset for email {email}: {ex.Message}");
            return new AuthResponseDto
            {
                Success = false,
                Message = "An error occurred while initiating password reset"
            };
        }
    }

    public async Task<AuthResponseDto> ResetPasswordAsync(ResetPasswordDto resetDto, CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(resetDto.Email) || 
                string.IsNullOrWhiteSpace(resetDto.ResetToken) ||
                string.IsNullOrWhiteSpace(resetDto.NewPassword))
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Email, reset token, and new password are required"
                };
            }

            if (resetDto.NewPassword.Length < 8)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Password must be at least 8 characters long"
                };
            }

            // Find user
            var userRepository = _unitOfWork.Repository<User>();
            var users = await userRepository.FindAsync(
                u => u.Email == resetDto.Email && 
                     u.PasswordResetToken == resetDto.ResetToken && 
                     !u.IsDeleted, 
                cancellationToken);
            var user = users.FirstOrDefault();

            if (user == null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid reset token or email"
                };
            }

            // Check if token has expired
            if (user.PasswordResetTokenExpires < DateTime.UtcNow)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Reset token has expired"
                };
            }

            // Update password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(resetDto.NewPassword, workFactor: 12);
            user.PasswordResetToken = null;
            user.PasswordResetTokenExpires = null;
            user.UpdatedAt = DateTime.UtcNow;

            await userRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation($"Password reset successfully for user: {resetDto.Email}");

            return new AuthResponseDto
            {
                Success = true,
                Message = "Password has been reset successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error resetting password for email {resetDto.Email}: {ex.Message}");
            return new AuthResponseDto
            {
                Success = false,
                Message = "An error occurred while resetting password"
            };
        }
    }

    public async Task<AuthResponseDto> ConfirmEmailAsync(string email, string confirmationToken, CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(confirmationToken))
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Email and confirmation token are required"
                };
            }

            // Find user
            var userRepository = _unitOfWork.Repository<User>();
            var users = await userRepository.FindAsync(
                u => u.Email == email && 
                     u.EmailConfirmationToken == confirmationToken && 
                     !u.IsDeleted, 
                cancellationToken);
            var user = users.FirstOrDefault();

            if (user == null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid email or confirmation token"
                };
            }

            // Check if token has expired
            if (user.EmailConfirmationTokenExpires < DateTime.UtcNow)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Confirmation token has expired"
                };
            }

            // Confirm email
            user.EmailConfirmed = true;
            user.EmailConfirmationToken = null;
            user.EmailConfirmationTokenExpires = null;
            user.UpdatedAt = DateTime.UtcNow;

            await userRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation($"Email confirmed for user: {email}");

            return new AuthResponseDto
            {
                Success = true,
                Message = "Email has been confirmed successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error confirming email for {email}: {ex.Message}");
            return new AuthResponseDto
            {
                Success = false,
                Message = "An error occurred while confirming email"
            };
        }
    }

    public async Task<AuthResponseDto> SendEmailConfirmationAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            // Find user
            var userRepository = _unitOfWork.Repository<User>();
            var user = await userRepository.GetByIdAsync(userId, cancellationToken);

            if (user == null || user.IsDeleted)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "User not found"
                };
            }

            if (user.EmailConfirmed)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Email is already confirmed"
                };
            }

            // Generate confirmation token using crypto-safe method
            byte[] tokenBytes = new byte[32];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(tokenBytes);
            }
            var confirmationToken = Convert.ToBase64String(tokenBytes);
            user.EmailConfirmationToken = confirmationToken;
            user.EmailConfirmationTokenExpires = DateTime.UtcNow.AddHours(24);

            await userRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation($"Email confirmation token generated for user: {user.Email}");

            return new AuthResponseDto
            {
                Success = true,
                Message = "Confirmation email has been sent",
                ConfirmationToken = confirmationToken // In production, this would be sent via email only
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending email confirmation for userId {userId}: {ex.Message}");
            return new AuthResponseDto
            {
                Success = false,
                Message = "An error occurred while sending confirmation email"
            };
        }
    }
}
