using GymManagementSystem.ViewModels.PlansViewModels;
using System.Collections;

namespace GymManagementSystem.Services.Contracts
{
    public interface IPlanService
    {
        public Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct=default!);

        public Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default!);

        public Task<bool> UpdatePlanAsync(int id , UpdatePlanViewModel UpdatedPlan , CancellationToken ct = default!);
        Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default);
    }
}
