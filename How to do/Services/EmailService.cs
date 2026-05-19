using System.Net;
using System.Net.Mail;

namespace HowToDoWeb.Services
{
    // 1. We create an Interface (Best Practice for Engineering)
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
    }

    // 2. We implement the interface
    public class EmailService : IEmailService
    {
        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            // Replace these with your actual test email and App Password
            var senderEmail = "yossifalbb@gmail.com";
            var appPassword = "hfad yvxh gxkt cqkz";

            var client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(senderEmail, appPassword)
            };

            var mailMessage = new MailMessage(
                from: senderEmail,
                to: toEmail,
                subject,
                body
            );

            await client.SendMailAsync(mailMessage);
        }
    }
}