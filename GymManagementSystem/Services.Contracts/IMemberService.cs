using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services.Contracts
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task <MemberDetailsViewModel?> GetMemberDetailsWithPlan(int id, CancellationToken ct = default);


    }
}
