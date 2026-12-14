using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.TrainerViewModels;
using System.Linq.Expressions;

namespace GymManagementSystem.Services.Contracts
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainers(CancellationToken ct = default);

        Task<T?> GetMemberAsync<T>(Expression<Func<Trainer, bool>> predicate,  CancellationToken ct = default) where T : class;

        Task<bool> CreateTrainerAsync(CreateTrainerViewModel trainerVM, CancellationToken ct);

        Task<bool> UpdateTrainerAsync(int id, TrainerEditViewModel trainerVM, CancellationToken ct = default);

        Task<bool> DeleteTrainerAsycn(int id, CancellationToken ct = default);


    }
}
