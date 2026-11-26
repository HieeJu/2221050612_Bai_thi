using System.Net.Sockets;
using System.Text.Encodings.Web;
using DemoMVC.Services;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using MimeKit;

namespace DemoMVC.Models.Process;

public sealed class SendMailService(
    IOptions<MailSettings> options,
    ILogger<SendMailService> logger,
    IWebHostEnvironment environment) : IEmailSender, IAppEmailSender
{
    private readonly MailSettings _settings = options.Value;

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var sent = await SendCoreAsync(email, subject, htmlMessage, isHtml: true);
        if (!sent)
        {
            throw new InvalidOperationException(
                "Email delivery failed. The message was saved to the local mailsSave folder.");
        }
    }

    public Task<bool> SendAsync(
        string recipient,
        string subject,
        string body,
        CancellationToken cancellationToken = default) =>
        SendCoreAsync(recipient, subject, body, isHtml: false, cancellationToken);

    private async Task<bool> SendCoreAsync(
        string recipient,
        string subject,
        string body,
        bool isHtml,
        CancellationToken cancellationToken = default)
    {
        var message = CreateMessage(recipient, subject, body, isHtml);

        try
        {
            if (string.IsNullOrWhiteSpace(_settings.Mail) ||
                string.IsNullOrWhiteSpace(_settings.Password) ||
                string.IsNullOrWhiteSpace(_settings.Host) ||
                _settings.Port is < 1 or > 65535)
            {
                throw new InvalidOperationException(
                    "MailSettings must include a valid Mail, Password, Host, and Port.");
            }

            using var client = new SmtpClient();
            await client.ConnectAsync(
                _settings.Host,
                _settings.Port,
                SecureSocketOptions.StartTls,
                cancellationToken);
            await client.AuthenticateAsync(_settings.Mail, _settings.Password, cancellationToken);
            await client.SendAsync(
                FormatOptions.Default,
                new SmtpSendRequest(message),
                cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);
            return true;
        }
        catch (Exception exception) when (
            exception is SmtpCommandException or SmtpProtocolException or IOException or
                SocketException or MailKit.Security.AuthenticationException or
                System.Security.Authentication.AuthenticationException or
                InvalidOperationException or TimeoutException)
        {
            logger.LogError(exception, "MailKit delivery failed; saving the message as an .eml file.");
            await SaveFallbackAsync(message);
            return false;
        }
    }

    private MimeMessage CreateMessage(string recipient, string subject, string body, bool isHtml)
    {
        var message = new MimeMessage();
        if (!string.IsNullOrWhiteSpace(_settings.Mail))
        {
            message.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Mail));
        }

        message.To.Add(MailboxAddress.Parse(recipient));
        message.Subject = subject;
        message.Body = new BodyBuilder
        {
            TextBody = body,
            HtmlBody = isHtml
                ? body
                : $"<html><body><pre>{HtmlEncoder.Default.Encode(body)}</pre></body></html>"
        }.ToMessageBody();

        return message;
    }

    private async Task SaveFallbackAsync(MimeMessage message)
    {
        var directory = Path.Combine(environment.ContentRootPath, "mailsSave");
        Directory.CreateDirectory(directory);

        var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}.eml";
        var filePath = Path.Combine(directory, fileName);
        await using var stream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write);
        await message.WriteToAsync(stream);

        logger.LogWarning("Undelivered email saved to {FallbackEmailPath}.", filePath);
    }
}
