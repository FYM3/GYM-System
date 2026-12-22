using GYMSystem.MailHelpers;
using GYMSystem.Services.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace GYMSystem.Services.Classes
{
    public class MailService : Interfaces.IMailService
    {
        public async Task SendEmailAsync(Email email)
        {
            var mail = new MimeMessage { Subject = email.Subject };
            mail.From.Add(new MailboxAddress("GYM System", "yousefmohamedeldodge@gmail.com"));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text = email.Body };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync("yousefmohamedeldodge@gmail.com", "sbmovmwrwhydvcea");
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
        }
    }
}