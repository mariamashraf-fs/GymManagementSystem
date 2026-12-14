using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.RepositoriesContracts
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {

        Task<IEnumerable<Membership>> GetAllMembershipsWithPlanAndMemberAsync(CancellationToken ct);

        Task<DateTime?> GetLatestMembershipEndDate(int memberId, CancellationToken ct);
    }
}
