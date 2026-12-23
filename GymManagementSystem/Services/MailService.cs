using GymManagementSystem.Settings;
using GymManagementSystem.Templates;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using IMailService = GymManagementSystem.Services.Contracts.IMailService;

namespace GymManagementSystem.Services
{
    public class MailService : IMailService
    {
        private readonly MailSetting _setting;
        public MailService(IOptions<MailSetting> options)
        {
            _setting = options.Value;
        }
        public async Task SendEmail(Email email)
        {

            // Email Message[MIME Message]
            var mail = new MimeMessage();

            // To
            mail.To.Add(MailboxAddress.Parse(email.To));

            // FROM[Display Name - Email]
            mail.From.Add(new MailboxAddress(_setting.DisplayName, _setting.Email));

            // SUBJECT
            mail.Subject = email.Subject;

            // BODY
            mail.Body = new TextPart("html")
            {
                Text = email.Body
            };


            // [Connect-Authenticate-SendMail-Dispose] smtp.gmail.com
            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_setting.Host, _setting.Port, MailKit.Security.SecureSocketOptions.SslOnConnect);
            smtp.AuthenticationMechanisms.Remove("XOAUTH2");
            await smtp.AuthenticateAsync(_setting.Email, _setting.Password);
            await smtp.SendAsync(mail);

            await smtp.DisconnectAsync(true);
        }
    }
}