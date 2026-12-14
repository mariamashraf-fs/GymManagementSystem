using GymManagementSystem.Entities;

namespace GymManagementSystem.RepositoriesContracts
{
    public interface IPlanRepository
    {
        public Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);

        public  Task<Plan?> GetByIdAsync(int id, CancellationToken ct=default);

        public Task<int> UpdateAsync( CancellationToken ct = default);
    }
}
