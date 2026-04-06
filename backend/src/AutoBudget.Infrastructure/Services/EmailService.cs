using AutoBudget.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;

namespace AutoBudget.Infrastructure.Services;

/// <summary>
/// Email service implementation using SMTP
/// </summary>
public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly string _smtpHost;
    private readonly int _smtpPort;
    private readonly string _smtpUsername;
    private readonly string _smtpPassword;
    private readonly string _fromEmail;
    private readonly string _appName;
    private readonly string _appUrl;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _logger = logger;
        _smtpHost = configuration["Email:SmtpHost"] ?? throw new InvalidOperationException("Email:SmtpHost not configured");
        _smtpPort = int.Parse(configuration["Email:SmtpPort"] ?? "587");
        _smtpUsername = configuration["Email:SmtpUsername"] ?? throw new InvalidOperationException("Email:SmtpUsername not configured");
        _smtpPassword = configuration["Email:SmtpPassword"] ?? throw new InvalidOperationException("Email:SmtpPassword not configured");
        _fromEmail = configuration["Email:FromEmail"] ?? throw new InvalidOperationException("Email:FromEmail not configured");
        _appName = configuration["Email:AppName"] ?? "AutoBudget AI";
        _appUrl = configuration["Email:AppUrl"] ?? "http://localhost:3000";
    }

    /// <summary>
    /// Send password reset email
    /// </summary>
    public async Task<bool> SendPasswordResetEmailAsync(string email, string resetToken, CancellationToken cancellationToken = default)
    {
        try
        {
            var resetUrl = $"{_appUrl}/reset-password?token={Uri.EscapeDataString(resetToken)}";
            var subject = "Reset Your Password";
            var body = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 5px; }}
        .header {{ background-color: #3b82f6; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ padding: 20px; }}
        .button {{ display: inline-block; background-color: #3b82f6; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px; margin: 20px 0; }}
        .footer {{ background-color: #f3f4f6; padding: 20px; text-align: center; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h2>{_appName}</h2>
        </div>
        <div class=""content"">
            <h3>Password Reset Request</h3>
            <p>Hello,</p>
            <p>We received a request to reset your password. Click the button below to proceed:</p>
            <a href=""{resetUrl}"" class=""button"">Reset Password</a>
            <p>Or copy this link: <a href=""{resetUrl}"">{resetUrl}</a></p>
            <p><strong>This link will expire in 24 hours.</strong></p>
            <p>If you didn't request this, you can safely ignore this email.</p>
        </div>
        <div class=""footer"">
            <p>&copy; 2026 {_appName}. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
            
            return await SendGenericEmailAsync(email, subject, body, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error sending password reset email to {email}: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Send email verification code
    /// </summary>
    public async Task<bool> SendEmailVerificationAsync(string email, string verificationCode, CancellationToken cancellationToken = default)
    {
        try
        {
            var verifyUrl = $"{_appUrl}/verify-email?email={Uri.EscapeDataString(email)}&code={Uri.EscapeDataString(verificationCode)}";
            var subject = "Verify Your Email Address";
            var body = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 5px; }}
        .header {{ background-color: #10b981; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ padding: 20px; }}
        .code {{ background-color: #f3f4f6; padding: 15px; text-align: center; font-size: 24px; font-weight: bold; letter-spacing: 5px; border-radius: 5px; margin: 20px 0; }}
        .button {{ display: inline-block; background-color: #10b981; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px; margin: 20px 0; }}
        .footer {{ background-color: #f3f4f6; padding: 20px; text-align: center; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h2>{_appName}</h2>
        </div>
        <div class=""content"">
            <h3>Email Verification</h3>
            <p>Hello,</p>
            <p>Thank you for creating an account! Please verify your email address to get started.</p>
            <div class=""code"">{verificationCode}</div>
            <p>Or click the button below:</p>
            <a href=""{verifyUrl}"" class=""button"">Verify Email</a>
            <p>Or copy this link: <a href=""{verifyUrl}"">{verifyUrl}</a></p>
            <p><strong>This code will expire in 24 hours.</strong></p>
        </div>
        <div class=""footer"">
            <p>&copy; 2026 {_appName}. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
            
            return await SendGenericEmailAsync(email, subject, body, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error sending email verification to {email}: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Send generic email
    /// </summary>
    public async Task<bool> SendGenericEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        try
        {
            using (var client = new SmtpClient(_smtpHost, _smtpPort))
            {
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(_smtpUsername, _smtpPassword);

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_fromEmail, _appName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(to);

                await client.SendMailAsync(mailMessage, cancellationToken);
                _logger.LogInformation($"Email sent successfully to {to}");
                return true;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error sending email to {to}: {ex.Message}");
            return false;
        }
    }
}
