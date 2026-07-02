using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using NexaFlow.Core.Interfaces;

namespace NexaFlow.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly string _smtpHost;
        private readonly int _smtpPort;
        private readonly string _fromEmail;
        private readonly string _appPassword;
        private readonly string _fromName;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _smtpHost = config["Integrations:Gmail:SmtpHost"] ?? "smtp.gmail.com";
            _smtpPort = int.Parse(config["Integrations:Gmail:SmtpPort"] ?? "587");
            _fromEmail = config["Integrations:Gmail:Email"] ?? string.Empty;
            _appPassword = config["Integrations:Gmail:AppPassword"] ?? string.Empty;
            _fromName = config["Integrations:Gmail:FromName"] ?? "NexaFlow";
            _logger = logger;
        }

        public async Task SendAsync(string to, string subject, string body, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(_fromEmail) || string.IsNullOrWhiteSpace(_appPassword))
            {
                _logger.LogWarning("Email not configured - skipping message");
                return;
            }

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_fromName, _fromEmail));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = WrapInTemplate(body)
            };

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(_smtpHost, _smtpPort, MailKit.Security.SecureSocketOptions.StartTls, ct);
            await client.AuthenticateAsync(_fromEmail, _appPassword, ct);
            await client.SendAsync(message, ct);
            await client.DisconnectAsync(true, ct);

            _logger.LogInformation("Email sent to {Recipient}", to);
        }

        private string WrapInTemplate(string content)
        {
            return $@"<!DOCTYPE html>
<html dir=""rtl"" lang=""ar""><head>
  <meta charset=""UTF-8"">
  <style>
    body {{ font-family: Arial, sans-serif; background: #f5f5f5; }}
    .container {{ max-width: 600px; margin: 20px auto; background: white; border-radius: 8px; padding: 30px; }}
    .header {{ background: #1a1a2e; color: white; padding: 20px; border-radius: 8px 8px 0 0; text-align: center; }}
    .content {{ padding: 20px; line-height: 1.6; }}
    .footer {{ text-align: center; color: #999; font-size: 12px; padding: 10px; }}
  </style>
</head>
<body>
  <div class=""container""><div class=""header""><h2>NexaFlow</h2></div><div class=""content"">{content}</div><div class=""footer"">NexaFlow Business Management Platform</div></div>
</body>
</html>";
        }
    }
}
