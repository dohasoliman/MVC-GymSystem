using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MVC2.MailHelpers;
using MVC2.Services.Interfaces;
using System.Net.Mail;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace MVC2.Services.Classes
{
    public class MailService : Interfaces.IMailService
    {
        private readonly MailSettings _options;

        public MailService(IOptions<MailSettings> options)
        {
            _options = options.Value;
        }
        public async Task SendEmailAsync(Email email)
        {
            var mail = new MimeMessage() { Subject = email.Subject };
            mail.From.Add(new MailboxAddress(_options.DisplayName, _options.Email));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text = email.Body };
            


            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_options.Host,_options.Port , SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_options.Email,_options.Password );
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
        }
    }
}
