using System.Net;
using System.Net.Mail;

namespace OnlineStore.Helpers;

public static class SmtpMailHelper
{
    public static async Task<bool> SendAsync(
        IConfiguration configuration,
        ILogger logger,
        string to,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        var host = configuration["Smtp:Host"];
        if (string.IsNullOrWhiteSpace(host))
        {
            logger.LogInformation("SMTP not configured. Skipping email to {To} ({Subject}).", to, subject);
            return false;
        }

        try
        {
            var port = int.TryParse(configuration["Smtp:Port"], out var parsedPort) ? parsedPort : 587;
            var from = configuration["Smtp:From"] ?? "noreply@xivqr.com";
            var username = configuration["Smtp:Username"];
            var password = configuration["Smtp:Password"];

            using var message = new MailMessage(from, to)
            {
                Subject = subject,
                Body = body,
                IsBodyHtml = false
            };

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            if (!string.IsNullOrWhiteSpace(username))
                client.Credentials = new NetworkCredential(username, password);

            await client.SendMailAsync(message, cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to send email to {To} ({Subject}).", to, subject);
            return false;
        }
    }
}
