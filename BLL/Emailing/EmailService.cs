using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;

namespace BLL.Emailing;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(
        IConfiguration configuration,
        ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendAsync(
        string recipientEmail,
        string subject,
        string htmlBody,
        CancellationToken cancellationToken = default)
    {
        string host = _configuration["Email:SmtpServer"]
            ?? "smtp.gmail.com";

        int port = int.TryParse(
            _configuration["Email:Port"], out int parsedPort)
            ? parsedPort
            : 587;

        string username =
            _configuration["Email:Username"] ?? "";

        string password =
            _configuration["Email:AppPassword"] ?? "";

        string fromEmail =
            _configuration["Email:FromEmail"] ?? username;

        string displayName =
            _configuration["Email:DisplayName"] ?? "Library Management System";

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(fromEmail))
        {
            throw new InvalidOperationException(
                "Gmail SMTP configuration is incomplete.");
        }

        using var message = new MailMessage();

        message.From = new MailAddress(fromEmail, displayName);
        message.To.Add(recipientEmail);
        message.Subject = subject;
        message.Body = htmlBody;
        message.IsBodyHtml = true;

        using var smtp = new SmtpClient(host, port)
        {
            EnableSsl = true,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(username, password),
            DeliveryMethod = SmtpDeliveryMethod.Network
        };

        try
        {
            await smtp.SendMailAsync(message, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Email could not be sent to {RecipientEmail}",
                recipientEmail);

            throw;
        }
    }
}