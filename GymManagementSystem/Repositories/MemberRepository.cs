using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.RepositoriesContracts;

namespace GymManagementSystem.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
           _dbContext = dbContext;
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id, CancellationToken ct)
        {
            return await _dbContext.Members.AsNoTracking()
                                           .Include(m=>m.MemberSubscriptions
                                           .Where(ms=>ms.EndDate>DateTime.Now)
                                           .OrderBy(ms=>ms.StartDate)
                                           .Take(1))
                                           .ThenInclude(m=>m.Plan)
                                           .FirstOrDefaultAsync(m=>m.Id==id,ct);
            
        }
    }
}
