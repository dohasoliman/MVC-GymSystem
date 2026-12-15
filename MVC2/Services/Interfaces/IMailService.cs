using MVC2.MailHelpers;

namespace MVC2.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmailAsync(Email email);
    }
}
