using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.RepositoriesContracts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositries
{
    public class SessionRepository : ISessionRepository
    {
        private readonly GymDbContext _context;

        public SessionRepository(GymDbContext context)
        {
            _context = context;
        }
        public async Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default)
        {
            return await _context.Sessions.AnyAsync(predicate,ct);
        }
    }
}
