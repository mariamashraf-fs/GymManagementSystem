using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services.Contracts
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task <MemberDetailsViewModel?> GetMemberDetailsWithPlan(int id, CancellationToken ct = default);

        Task <bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);

        Task<UpdateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken ct = default);

        Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);

        Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default);


    }
}
