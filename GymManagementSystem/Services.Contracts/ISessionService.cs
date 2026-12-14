using GymManagementSystem.ViewModels.SessionViewModels;

namespace GymManagementSystem.Services.Contracts
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        Task<CreateSessionViewModel> GetCreateViewModelAsync(CancellationToken ct = default);
        Task<(bool Success, string? ErrorMessage)> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default);
        Task<(bool Success, string? ErrorMessage)> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default);
        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);
    }
}