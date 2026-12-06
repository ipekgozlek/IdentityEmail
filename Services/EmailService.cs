using IdentityEmail.Models;
using MailKit;
using MailKit.Net.Smtp;
using MimeKit;

namespace IdentityEmail.Services
{
    public interface IEmailService
    {
        Task SendAsync(string toEmail, string toName, string subject, string body);
    }
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendAsync(string toEmail, string toName, string subject, string body)
        {
            MimeMessage mimeMessage = new MimeMessage();

            MailboxAddress mailboxAddressFrom = new MailboxAddress("Identity Postane", _configuration["Smtp:Email"]);
            mimeMessage.From.Add(mailboxAddressFrom);

            MailboxAddress mailboxAddressTo = new MailboxAddress(toName, toEmail);
            mimeMessage.To.Add(mailboxAddressTo);

            mimeMessage.Subject = subject;

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.TextBody = body;
            mimeMessage.Body = bodyBuilder.ToMessageBody();


            SmtpClient smtpClient = new SmtpClient();// Not: MailKit'in SmtpClient'ı kullanılıyor (System.Net.Mail'deki değil)


            await smtpClient.ConnectAsync(_configuration["Smtp:Host"], _configuration.GetValue<int>("Smtp:Port"), false);
            await smtpClient.AuthenticateAsync(_configuration["Smtp:Email"], _configuration["Smtp:Password"]);
            await smtpClient.SendAsync(mimeMessage); // Not: MailKit'in SmtpClient'ı kullanılıyor (System.Net.Mail'deki değil)
          

            await smtpClient.DisconnectAsync(true);
        }
    }
}
