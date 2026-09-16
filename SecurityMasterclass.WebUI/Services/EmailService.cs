using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace SecurityMasterclass.WebUI.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> options)
        {
            _emailSettings = options.Value;
        }

        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string body)


        {
            var mailMessage = new MailMessage
            {
                From = new MailAddress(_emailSettings.SenderEmail),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);
            using var smtpClient = new SmtpClient(
                _emailSettings.Host,
                _emailSettings.Port
            );

            smtpClient.EnableSsl = true;
            smtpClient.UseDefaultCredentials = false;

            var appPassword = _emailSettings.AppPassword.Replace(" ", "");

            smtpClient.Credentials = new NetworkCredential(
                _emailSettings.SenderEmail,
                appPassword
            ); await smtpClient.SendMailAsync(mailMessage);
        }

    }
}