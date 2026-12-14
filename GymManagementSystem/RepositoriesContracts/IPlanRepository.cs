using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.RepositoriesContracts
{
    public interface IPlanRepository
    {
        public Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? predicate = default, CancellationToken ct = default);


        public Task<Plan?> GetByIdAsync(int id, CancellationToken ct=default);

        public Task<int> UpdateAsync( CancellationToken ct = default);
    }
}
