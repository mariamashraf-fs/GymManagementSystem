using GymManagementSystem.Entities;

namespace GymManagementSystem.RepositoriesContracts
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetSessionWithTrainerAsync(CancellationToken ct = default);
        Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default);
    }
}