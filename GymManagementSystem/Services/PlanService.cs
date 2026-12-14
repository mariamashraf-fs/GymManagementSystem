using GymManagementSystem.Repositories;
using GymManagementSystem.RepositoriesContracts;
using GymManagementSystem.Services.Contracts;
using GymManagementSystem.ViewModels.PlansViewModels;

namespace GymManagementSystem.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            //IPlanRepository planRepository = planRepository;
            var plans = await _planRepository.GetAllAsync(null, ct);
            var planViewModel = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive

            });
            return planViewModel;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
                return null;


            if (await HasActiveMemberships(id, ct))
                return null;

            var planToUpdate = new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return planToUpdate;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel Updatedplan, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
                return false;

            if (await HasActiveMemberships(id, ct))
                return false;

            plan.Price = Updatedplan.Price;
            plan.DurationDays = Updatedplan.DurationDays;
            plan.Description = Updatedplan.Description;

            plan.UpdatedAt = DateTime.Now;
            var result = await _planRepository.UpdateAsync(ct) > 0;
            return result;
        }


        public async Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null)
                return false;

            if (plan.IsActive && await HasActiveMemberships(id, ct))
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }

        private async Task<bool> HasActiveMemberships(int planId, CancellationToken ct)
        {
            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);

            return hasActiveMemberships;


        }

    }


}