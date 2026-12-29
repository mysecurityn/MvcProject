using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MVCProject.MailHelper;
using System.Text;

namespace MVCProject.Services.Classes
{
    public class MailService : Interfaces.IMailService
    {
        private readonly MailSettings _settings;
        private readonly ILogger<MailService> _logger;

        public MailService(IOptions<MailSettings> options, ILogger<MailService> logger)
        {
            _settings = options.Value;
            _logger = logger;
        }

        public async Task SendEmail(Email email)
        {
            var password = _settings.Password?.Replace(" ", string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(_settings.Email) || string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("MailSettings Email or Password is missing.");

            var mail = new MimeMessage();
            mail.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Email));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Subject = email.Subject;
            mail.Body = new BodyBuilder { HtmlBody = email.Body }.ToMessageBody();

            using var logStream = new MemoryStream();
            using var protocolLogger = new ProtocolLogger(logStream, leaveOpen: true) { RedactSecrets = true };
            using var smtp = new SmtpClient(protocolLogger);

            try
            {
                await smtp.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls);

                if (smtp.AuthenticationMechanisms.Contains("PLAIN"))
                {
                    smtp.AuthenticationMechanisms.Clear();
                    smtp.AuthenticationMechanisms.Add("PLAIN");
                }

                await smtp.AuthenticateAsync(_settings.Email, password);
                await smtp.SendAsync(mail);
            }
            catch (Exception ex)
            {
                var transcript = Encoding.UTF8.GetString(logStream.ToArray());
                _logger.LogError(ex, "SMTP send failed for {Host}:{Port}. Transcript:\n{Transcript}", _settings.Host, _settings.Port, transcript);

                var serverLines = transcript
                    .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Where(l => l.StartsWith("S:", StringComparison.Ordinal))
                    .TakeLast(4);
                var serverDetail = string.Join(" | ", serverLines);

                throw new InvalidOperationException(
                    string.IsNullOrWhiteSpace(serverDetail)
                        ? $"Failed to send email: {ex.Message}"
                        : $"Failed to send email ({ex.Message}). Server response: {serverDetail}",
                    ex);
            }
            finally
            {
                if (smtp.IsConnected)
                    await smtp.DisconnectAsync(true);
            }
        }
    }
}
