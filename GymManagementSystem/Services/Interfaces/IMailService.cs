using GymManagementSystem.MailHelpers;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmail(Email email);
    }
}
