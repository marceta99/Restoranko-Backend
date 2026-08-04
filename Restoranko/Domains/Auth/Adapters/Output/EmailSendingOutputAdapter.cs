using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Restoranko.Domains.Auth.Ports.Output;
using Restoranko.Infrastructure.Configuration;
using Restoranko.Shared;

namespace Restoranko.Domains.Auth.Adapters.Output;

public sealed class EmailSendingOutputAdapter(
    IOptions<EmailSettings> settings,
    ILogger<EmailSendingOutputAdapter> logger) : IEmailSendingOutputAdapter
{
    private readonly EmailSettings _settings = settings.Value;

    public async Task<Result> SendAsync(string toEmail, string fromName, string subject, string htmlBody)
    {
        try
        {
            using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                Credentials = new NetworkCredential(_settings.Username, _settings.Password),
                EnableSsl = true
            };

            var message = new MailMessage
            {
                From = new MailAddress(_settings.FromEmail, fromName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };
            message.To.Add(toEmail);

            await client.SendMailAsync(message);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send email to {ToEmail} with subject '{Subject}'", toEmail, subject);
            return Error.Unexpected("Email.SendFailed", "Failed to send email.");
        }
    }
}
