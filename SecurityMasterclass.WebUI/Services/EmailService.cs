using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SecurityMasterclass.DataAccessLayer.Concrete;
using System.Net;
using System.Net.Mail;

namespace SecurityMasterclass.WebUI.Services
{
    public class EmailService : IEmailService
    {
        private readonly Context _context;
        private readonly EmailSettings _secretSettings;

        public EmailService(
            Context context,
            IOptions<EmailSettings> options)
        {
            _context = context;
            _secretSettings = options.Value;
        }


        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string body)
        {
            // =====================================================
            // DATABASE EMAIL SETTINGS
            // =====================================================

            var emailSetting =
                await _context.EmailSettings
                    .AsNoTracking()
                    .OrderBy(x => x.EmailSettingId)
                    .FirstOrDefaultAsync();


            // Henüz panelden ayar oluşturulmamışsa
            // eski configuration değerlerine geri dön.
            var host =
                emailSetting?.Host
                ?? _secretSettings.Host;

            var port =
                emailSetting?.Port
                ?? _secretSettings.Port;

            var senderEmail =
                !string.IsNullOrWhiteSpace(
                    emailSetting?.SenderEmail)
                    ? emailSetting.SenderEmail
                    : _secretSettings.SenderEmail;

            var senderName =
                !string.IsNullOrWhiteSpace(
                    emailSetting?.SenderName)
                    ? emailSetting.SenderName
                    : "SecurityMasterclass";

            var enableSsl =
                emailSetting?.EnableSsl
                ?? true;


            // =====================================================
            // EMAIL SYSTEM ENABLED?
            // =====================================================

            if (emailSetting != null &&
                !emailSetting.IsEnabled)
            {
                return;
            }


            // =====================================================
            // APP PASSWORD
            // =====================================================

            var appPassword =
                _secretSettings.AppPassword?
                    .Replace(" ", "");


            if (string.IsNullOrWhiteSpace(appPassword))
            {
                throw new InvalidOperationException(
                    "SMTP App Password yapılandırılmamış."
                );
            }


            // =====================================================
            // MAIL MESSAGE
            // =====================================================

            using var mailMessage =
                new MailMessage
                {
                    From =
                        new MailAddress(
                            senderEmail,
                            senderName
                        ),

                    Subject = subject,

                    Body = body,

                    IsBodyHtml = true
                };


            mailMessage.To.Add(toEmail);


            // =====================================================
            // SMTP CLIENT
            // =====================================================

            using var smtpClient =
                new SmtpClient(
                    host,
                    port
                );


            smtpClient.EnableSsl =
                enableSsl;

            smtpClient.UseDefaultCredentials =
                false;


            smtpClient.Credentials =
                new NetworkCredential(
                    senderEmail,
                    appPassword
                );


            // =====================================================
            // SEND
            // =====================================================

            await smtpClient.SendMailAsync(
                mailMessage
            );
        }
    }
}