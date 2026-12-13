using eTeren.Model.Messages;
using eTeren.Model.Options;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace eTeren.Worker.Email;

public sealed class SmtpEmailSender(SmtpOptions options)
{
    private const string SenderName = "eTeren";

    // On this port the connection is encrypted from the first byte; on other ports it is upgraded with STARTTLS.
    private const int ImplicitTlsPort = 465;

    public async Task SendAsync(EmailRequested email, CancellationToken cancellationToken)
    {
        using var message = new MimeMessage();
        message.From.Add(new MailboxAddress(SenderName, options.From));
        message.To.Add(new MailboxAddress(string.Empty, email.To));
        message.Subject = email.Subject;
        message.Body = new TextPart("plain") { Text = email.Body };

        using var client = new SmtpClient();
        await client.ConnectAsync(options.Host, options.Port, GetSocketOptions(), cancellationToken);
        await client.AuthenticateAsync(options.User, options.Password, cancellationToken);
        await client.SendAsync(new SmtpSendRequest(message), cancellationToken);
        await client.DisconnectAsync(quit: true, cancellationToken);
    }

    private SecureSocketOptions GetSocketOptions()
    {
        if (!options.UseSsl)
        {
            return SecureSocketOptions.None;
        }

        return options.Port == ImplicitTlsPort ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls;
    }
}
