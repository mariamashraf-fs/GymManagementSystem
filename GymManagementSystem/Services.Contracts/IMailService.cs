using GymManagementSystem.Templates;

namespace GymManagementSystem.Services.Contracts
{
    public interface IMailService
    {
        Task SendEmail(Email email);
    }
}
