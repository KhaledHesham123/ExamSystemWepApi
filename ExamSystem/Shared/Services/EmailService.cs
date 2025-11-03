using ExamSystem.Shared.SharedInterfaces;
using System.Net;
using System.Net.Mail;

namespace ExamSystem.Shared.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendPasswordResetEmailAsync(string email, string token)
        {
            var smtpServer = _configuration["EmailSettings:SmtpServer"];
            var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"]!);
            var smtpUser = _configuration["EmailSettings:SmtpUsername"];
            var smtpPass = _configuration["EmailSettings:SmtpPassword"];
            var fromAddress = _configuration["EmailSettings:FromAddress"];
            var fromName = _configuration["EmailSettings:FromName"];

            var resetLink = $"https://examsystem.com/reset-password?token={token}&email={email}";

            var message = new MailMessage
            {
                From = new MailAddress(fromAddress!, fromName),
                Subject = "Reset your password",
                Body = $"""
                <h2>Password Reset</h2>
                <p>Click the link below to reset your password:</p>
                <a href="{resetLink}">Reset Password</a>
                """,
                IsBodyHtml = true
            };

            message.To.Add(email);

            using var client = new SmtpClient(smtpServer, smtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(smtpUser, smtpPass)
            };

            try
            {
                await client.SendMailAsync(message);
                _logger.LogInformation("Password reset email sent to {Email}", email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send password reset email to {Email}", email);
                throw; 
            }
        }
    }
}
