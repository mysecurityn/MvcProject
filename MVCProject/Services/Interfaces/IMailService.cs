using MVCProject.MailHelper;

namespace MVCProject.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmail(Email email);
    }
}
