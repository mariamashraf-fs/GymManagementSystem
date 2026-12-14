using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.RepositoriesContracts;
using GymManagementSystem.Services.Contracts;
using GymManagementSystem.ViewModels.SessionViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Services
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IMapper _mapper;

        public SessionService(
            ISessionRepository sessionRepository,
            IGenericRepository<Trainer> trainerRepository,
            IMapper mapper)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetSessionWithTrainerAsync(ct);
            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdWithTrainerAsync(id, ct);
            if (session is null)
                return null;

            return _mapper.Map<SessionViewModel>(session);
        }

        public async Task<CreateSessionViewModel> GetCreateViewModelAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return new CreateSessionViewModel
            {
                Trainers = BuildTrainerSelectList(trainers)
            };
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.EndDate <= model.StartDate)
                return (false, "End date/time must be after start date/time.");

            if (model.StartDate < DateTime.Now)
                return (false, "Start date/time cannot be in the past.");

            var trainerExists = await _trainerRepository.AnyAsync(t => t.Id == model.TrainerId, ct);
            if (!trainerExists)
                return (false, "Selected trainer was not found.");

            var session = _mapper.Map<Session>(model);
            var saved = await _sessionRepository.AddAsync(session, ct) > 0;
            return saved
                ? (true, null)
                : (false, "Failed to create session.");
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, ct: ct);
            if (session is null)
                return null;

            if (session.StartDate <= DateTime.Now)
                return null;

            var vm = _mapper.Map<UpdateSessionViewModel>(session);
            var trainers = await _trainerRepository.GetAllAsync(ct);
            vm.Trainers = BuildTrainerSelectList(trainers, session.TrainerId);
            return vm;
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, true, ct);
            if (session is null)
                return (false, "Session was not found.");

            if (session.StartDate <= DateTime.Now)
                return (false, "Started or completed sessions cannot be edited.");

            if (model.EndDate <= model.StartDate)
                return (false, "End date/time must be after start date/time.");

            if (model.StartDate < DateTime.Now)
                return (false, "Start date/time cannot be in the past.");

            var trainerExists = await _trainerRepository.AnyAsync(t => t.Id == model.TrainerId, ct);
            if (!trainerExists)
                return (false, "Selected trainer was not found.");

            _mapper.Map(model, session);
            session.UpdatedAt = DateTime.UtcNow;

            var saved = await _sessionRepository.UpdateAsync(ct) > 0;
            return saved
                ? (true, null)
                : (false, "Failed to update session.");
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, true, ct);
            if (session is null)
                return false;

            if (session.StartDate <= DateTime.Now && session.EndDate >= DateTime.Now)
                return false;

            return await _sessionRepository.DeleteAsync(session, ct) > 0;
        }

        private static IEnumerable<SelectListItem> BuildTrainerSelectList(IEnumerable<Trainer> trainers, int? selectedId = null)
        {
            return trainers.Select(t => new SelectListItem
            {
                Value = t.Id.ToString(),
                Text = $"{t.Name} ({t.Specialities})",
                Selected = selectedId.HasValue && t.Id == selectedId.Value
            });
        }
    }
}