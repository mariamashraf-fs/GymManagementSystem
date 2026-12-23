using GymManagementSystem.ViewModels.AnalyticsViewModels;

namespace GymManagementSystem.Services.Contracts
{
    public interface IAnalyticService
    {
        Task<AnalyticsViewModels> GetAnalyticsAsync(CancellationToken ct = default);
    }
}
