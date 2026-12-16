using IdentityEmail.Models;
using MailKit.Security;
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


            using var smtpClient = new SmtpClient();

            var host = _configuration["Smtp:Host"];
            var port = _configuration.GetValue<int>("Smtp:Port");

            // 465: bağlantı baştan şifreli açılır.
            // 587: düz bağlanır, sonra TLS'e geçer. TLS'e geçemezse hata verir, şifresiz devam etmez.
            var secureOption = port == 465
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTls;

            await smtpClient.ConnectAsync(host, port, secureOption);
            await smtpClient.AuthenticateAsync(_configuration["Smtp:Email"], _configuration["Smtp:Password"]);
            await smtpClient.SendAsync(mimeMessage); // Not: MailKit'in SmtpClient'ı kullanılıyor (System.Net.Mail'deki değil)
          

            await smtpClient.DisconnectAsync(true);
        }
    }
}
