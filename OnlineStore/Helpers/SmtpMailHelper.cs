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
        CancellationToken cancellationToken = default,
        bool isBodyHtml = true)
    {
        var host = configuration["Smtp:Host"];
        if (string.IsNullOrWhiteSpace(host))
        {
            logger.LogInformation("SMTP not configured. Skipping email to {To} ({Subject}).", to, subject);
            return false;
        }

        var username = configuration["Smtp:Username"];
        var password = configuration["Smtp:Password"];
        if (string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning(
                "SMTP password is missing. Set the Smtp__Password environment variable (Mailtrap API token). Skipping email to {To}.",
                to);
            return false;
        }

        try
        {
            var port = int.TryParse(configuration["Smtp:Port"], out var parsedPort) ? parsedPort : 587;
            var fromAddress = configuration["Smtp:From"] ?? "hello@demomailtrap.co";
            var fromName = configuration["Smtp:FromName"] ?? "Urban Attire";

            using var message = new MailMessage
            {
                From = new MailAddress(fromAddress, fromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = isBodyHtml
            };
            message.To.Add(to);

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Credentials = new NetworkCredential(
                    string.IsNullOrWhiteSpace(username) ? "api" : username,
                    password)
            };

            await client.SendMailAsync(message, cancellationToken);
            logger.LogInformation("Email sent to {To} ({Subject}).", to, subject);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to send email to {To} ({Subject}).", to, subject);
            return false;
        }
    }
}
