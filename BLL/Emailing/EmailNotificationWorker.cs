using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BLL.Emailing;

public class EmailNotificationWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EmailNotificationWorker> _logger;

    public EmailNotificationWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<EmailNotificationWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "LMS Email Notification Worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingNotificationsAsync(stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while processing email notifications.");
            }

            await Task.Delay(
                TimeSpan.FromSeconds(10),
                stoppingToken);
        }

        _logger.LogInformation(
            "LMS Email Notification Worker stopped.");
    }

    private async Task ProcessPendingNotificationsAsync(
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<LmsDbContext>();

        var emailService = scope.ServiceProvider
            .GetRequiredService<IEmailService>();

        var notifications = await db.EmailNotifications
            .Where(x => x.Status == "Pending")
            .OrderBy(x => x.CreatedAt)
            .Take(10)
            .ToListAsync(cancellationToken);

        foreach (var notification in notifications)
        {
            if (cancellationToken.IsCancellationRequested)
                break;

            try
            {
                string subject;
                string body;

                if (notification.NotificationType == "BookIssued")
                {
                    subject = "Book Issued Successfully - LMS";

                    body = BuildEmailBody(
                        "Book Issued Successfully",
                        "A book has been issued to your library account.",
                        notification.LoanId);
                }
                else if (notification.NotificationType == "BookReturned")
                {
                    subject = "Book Returned Successfully - LMS";

                    body = BuildEmailBody(
                        "Book Returned Successfully",
                        "Your book return has been recorded successfully.",
                        notification.LoanId);
                }
                else
                {
                    _logger.LogWarning(
                        "Unknown notification type: {NotificationType}",
                        notification.NotificationType);

                    notification.Status = "Failed";
                    notification.ErrorMessage =
                        "Unknown notification type.";

                    await db.SaveChangesAsync(cancellationToken);
                    continue;
                }

                await emailService.SendAsync(
                    notification.RecipientEmail,
                    subject,
                    body,
                    cancellationToken);

                notification.Status = "Sent";
                notification.SentAt = DateTime.UtcNow;
                notification.ErrorMessage = null;

                await db.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "Notification {NotificationId} sent successfully.",
                    notification.NotificationId);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                notification.Status = "Failed";
                notification.ErrorMessage =
                    ex.Message.Length > 2000
                        ? ex.Message[..2000]
                        : ex.Message;

                await db.SaveChangesAsync(cancellationToken);

                _logger.LogError(
                    ex,
                    "Notification {NotificationId} failed.",
                    notification.NotificationId);
            }
        }
    }

    private static string BuildEmailBody(
        string heading,
        string message,
        int loanId)
    {
        return $"""
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1.0">
        </head>
        <body style="margin:0;padding:25px;background:#f4f6f4;font-family:Arial,sans-serif;">
            <div style="max-width:600px;margin:auto;background:#ffffff;border-radius:10px;overflow:hidden;">

                <div style="background:#173f35;padding:25px;text-align:center;">
                    <h2 style="color:#ffffff;margin:0;">
                        Library Management System
                    </h2>
                </div>

                <div style="padding:30px;color:#333333;">
                    <h2 style="color:#173f35;">{heading}</h2>

                    <p style="font-size:15px;line-height:1.7;">
                        {message}
                    </p>

                    <p style="font-size:14px;">
                        <strong>Loan Reference:</strong> #{loanId}
                    </p>

                    <p style="font-size:14px;line-height:1.7;">
                        Thank you for using the Library Management System.
                        Please contact your library if you have any questions.
                    </p>
                </div>

                <div style="background:#102d26;padding:18px;text-align:center;">
                    <p style="color:#ffffff;font-size:12px;margin:0;">
                        Library Management System
                    </p>
                </div>

            </div>
        </body>
        </html>
        """;
    }
}