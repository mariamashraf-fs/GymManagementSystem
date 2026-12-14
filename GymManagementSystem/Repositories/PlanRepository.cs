using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.RepositoriesContracts;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        //private GymDbContext DbContext = new GymDbContext(); 

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? predicate = default, CancellationToken ct = default)
        {
            IQueryable<Plan> query = _dbContext.Plans.AsNoTracking();

            if (predicate is not null)
            {
                query = query.Where(predicate);
            }

            return await query.ToListAsync(ct);
        }


        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _dbContext.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }

        }
    }
}