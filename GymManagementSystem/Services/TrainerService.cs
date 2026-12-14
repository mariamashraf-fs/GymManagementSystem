using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.RepositoriesContracts;
using GymManagementSystem.Repositries;
using GymManagementSystem.Services.Contracts;
using GymManagementSystem.ViewModels.TrainerViewModels;
using System.Linq.Expressions;

namespace GymManagementSystem.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, ISessionRepository sessionRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _mapper = mapper;
        }



        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainers(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<T?> GetMemberAsync<T>(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default) where T : class
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(predicate, false, ct);

            if (trainer is null)
                return null;

            return _mapper.Map<T>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel trainerVM, CancellationToken ct)
        {
            /*1. Email and Phone must be unique*/

            if (await _trainerRepository.AnyAsync(trainer => trainer.Email == trainerVM.Email, ct))
                return false;

            if (await _trainerRepository.AnyAsync(trainer => trainer.Phone == trainerVM.Phone, ct))
                return false;

            var trainer = _mapper.Map<Trainer>(trainerVM);

            return await _trainerRepository.CreateAsync(trainer, ct) > 0;

        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerEditViewModel trainerVM, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(member => member.Id == id, true, ct);

            if (trainer is null)
                return false;

            // Bussiness Validation
            if (await _trainerRepository.AnyAsync(trainer => trainer.Email == trainerVM.Email && trainer.Id != id, ct))
                return false;

            if (await _trainerRepository.AnyAsync(trainer => trainer.Phone == trainerVM.Phone && trainer.Id != id, ct))
                return false;

            // Auto-update
            _mapper.Map(trainerVM, trainer);

            await _trainerRepository.UpdateAsync(ct);
            return true;



        }

        public async Task<bool> DeleteTrainerAsycn(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(trainer => trainer.Id == id, true, ct);

            if (trainer is null)
                return false;

            if (await _sessionRepository.AnyAsync(session => session.TrainerId == id, ct))
                return false;

            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }
    }
}