using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.Infrastructure.Extensions
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body, bool isHtml = true);
        Task SendEmailVerificationAsync(string to, string userName, string verificationLink, string language = "ar");
        Task SendWelcomeEmailAsync(string to, string userName, string language = "ar");
        Task SendPasswordResetEmailAsync(string to, string userName, string resetLink, string language = "ar");
        Task SendPlayerRegistrationEmailAsync(string to, string parentName, string playerName, string academyName, string language = "ar");
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly EmailSettings _emailSettings;
        private readonly IEmailTemplateService _templateService;

        public EmailService(IConfiguration configuration , IEmailTemplateService templateService)
        {
            _configuration = configuration;
            _templateService = templateService;
            _emailSettings = _configuration.GetSection("EmailSettings").Get<EmailSettings>();
        }

        // ------------------------------
        // General Send Email
        // ------------------------------
        public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = true)
        {
            using var client = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort)
            {
                Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = isHtml
            };
            mailMessage.To.Add(to);

            await client.SendMailAsync(mailMessage);
        }

        // ------------------------------
        // Email Verification
        // ------------------------------
        public async Task SendEmailVerificationAsync(string toEmail, string userName, string verificationLink, string language = "ar")
        {
            var subject = language?.ToLower() == "ar" ? "تأكيد البريد الإلكتروني - تكوين" : "Email Verification - Takwin";
            var htmlBody = _templateService.GetEmailVerificationTemplate(userName, verificationLink, language);

            await SendEmailAsync(toEmail, subject, htmlBody);
        }

        // ------------------------------
        // Welcome Email
        // ------------------------------
        public async Task SendWelcomeEmailAsync(string toEmail, string userName, string language = "ar")
        {
            var subject = language?.ToLower() == "ar" ? "مرحباً بك في تكوين!" : "Welcome to Takwin!";
            var htmlBody = _templateService.GetWelcomeTemplate(userName, language);

            await SendEmailAsync(toEmail, subject, htmlBody);
        }

        // ------------------------------
        // Password Reset Email
        // ------------------------------
        public async Task SendPasswordResetEmailAsync(string to, string userName, string resetLink, string language = "ar")
        {
            var subject = language?.ToLower() == "ar" ? "إعادة تعيين كلمة المرور - تكوين" : "Password Reset - Takwin";
            var htmlBody = _templateService.GetPasswordResetTemplate(userName, resetLink, language);

            await SendEmailAsync(to, subject, htmlBody);
        }

        // ------------------------------
        // Player Registration Email
        // ------------------------------
        public async Task SendPlayerRegistrationEmailAsync(string to, string parentName, string playerName, string academyName, string language = "ar")
        {
            var subject = language?.ToLower() == "ar" ? "تسجيل لاعب جديد - تكوين" : "New Player Registration - Takwin";
            var htmlBody = _templateService.GetPlayerRegistrationTemplate(parentName, playerName, academyName, language);

            await SendEmailAsync(to, subject, htmlBody);
        }
    }

    // ------------------------------
    // Helper class to bind EmailSettings from appsettings.json
    // ------------------------------
    public class EmailSettings
    {
        public string SmtpServer { get; set; } = string.Empty;
        public int SmtpPort { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
