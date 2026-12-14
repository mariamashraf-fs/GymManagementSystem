using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.RepositoriesContracts;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Session>> GetSessionWithTrainerAsync(CancellationToken ct = default)
        {
            return await _dbContext.Sessions
                .Include(session => session.Trainer)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Sessions
                .Include(session => session.Trainer)
                .AsNoTracking()
                .FirstOrDefaultAsync(session => session.Id == id, ct);
        }
    }
}