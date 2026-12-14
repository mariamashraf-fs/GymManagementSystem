using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.RepositoriesContracts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositries
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _context;

        public TrainerRepository(GymDbContext context)
        {
            _context = context;
        }

        

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct)
        {
           return await _context.Trainers.AsNoTracking().ToListAsync();
            
        }

        public async Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> predicate, bool tracking = false, CancellationToken ct=default)
        {
          return (tracking? await _context.Trainers.FirstOrDefaultAsync(predicate, ct): await _context.Trainers.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct)
        {
           return  await _context.Trainers.AnyAsync(predicate, ct);
        }

        public async Task<int> CreateAsync(Trainer trainer, CancellationToken ct)
        {
            _context.Trainers.Add(trainer);
           return await _context.SaveChangesAsync();
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(Trainer trainerToDelete, CancellationToken ct)
        {
            _context.Trainers.Remove(trainerToDelete);
            return await _context.SaveChangesAsync();
        }
    }
}
