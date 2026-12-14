using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.RepositoriesContracts;
using System.Linq.Expressions;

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
                                           .Include(m => m.MemberSubscriptions
                                           .Where(ms => ms.EndDate > DateTime.Now)
                                           .OrderBy(ms => ms.StartDate)
                                           .Take(1))
                                           .ThenInclude(m => m.Plan)
                                           .FirstOrDefaultAsync(m => m.Id == id, ct);

        }


        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Members.AnyAsync(predicate, ct);
        }

        public async Task<int> AddMemberAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Add(member);

            return await SaveAllAsync();
        }

        public async Task<Member?> FirstOrDefault(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {

            var member = await (tracking ? _dbContext.Members.FirstOrDefaultAsync(predicate, ct)
                : _dbContext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
            return member;
        }

        public async Task<int> UpdateMemberAsync(CancellationToken ct = default)
        {
            return await SaveAllAsync();
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(member);
            return await SaveAllAsync();
        }

        private async Task<int> SaveAllAsync()
        {
            try
            {
                return await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;

            }
        }
    }
}
