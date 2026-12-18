using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace NotificationService.Api.Services;

public class EmailService( IConfiguration configuration) : IEmailService
{
    public async Task SendEmailAsync(
        string to,
        string subject,
        string body)
    {
        
        var emailSettings = configuration.GetSection("EmailSettings");

        var senderName = emailSettings["SenderName"] ?? "MoviePlatform";
        var senderEmail = emailSettings["SenderEmail"]
                          ?? throw new InvalidOperationException("SenderEmail is missing.");

        var username = emailSettings["Username"]
                       ?? throw new InvalidOperationException("Email Username is missing.");

        var password = emailSettings["Password"]
                       ?? throw new InvalidOperationException("Email Password is missing.");

        var host = emailSettings["Host"]
                   ?? throw new InvalidOperationException("Email Host is missing.");

        var port = int.Parse(emailSettings["Port"]
                             ?? throw new InvalidOperationException("Email Port is missing."));

        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(senderName, senderEmail));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;

        message.Body = new TextPart("plain")
        {
            Text = body
        };

        using (var smtp = new SmtpClient())
        {
            var secureOption = port == 465
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTls;

            await smtp.ConnectAsync(host, port, secureOption);
            await smtp.AuthenticateAsync(username, password);

            await smtp.SendAsync(new SmtpSendRequest(message));

            await smtp.DisconnectAsync(true);
        }
    }
}