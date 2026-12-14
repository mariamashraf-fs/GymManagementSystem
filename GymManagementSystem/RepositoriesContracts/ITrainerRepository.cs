using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.RepositoriesContracts
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct);

        Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> predicate, bool tracking = false, CancellationToken ct=default);

        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct);

        Task<int> CreateAsync(Trainer trainer, CancellationToken ct);

        Task<int> UpdateAsync(CancellationToken ct = default);

        Task<int> DeleteAsync(Trainer trainerToDelete, CancellationToken ct);
    }
}
