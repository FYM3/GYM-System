using GYMSystem.MailHelpers;

namespace GYMSystem.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmailAsync(Email email);

    }
}
