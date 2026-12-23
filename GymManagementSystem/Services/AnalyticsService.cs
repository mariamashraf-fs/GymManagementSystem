using GymManagementSystem.Entities;
using GymManagementSystem.RepositoriesContracts;
using GymManagementSystem.Services.Contracts;
using GymManagementSystem.ViewModels.AnalyticsViewModels;

namespace GymManagementSystem.Services
{
    public class AnalyticsService : IAnalyticService
    {
        private readonly IGenericRepository<Member> _memberRepository;
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IGenericRepository<Session> _sessionRepository;
        private readonly IGenericRepository<Plan> _planRepository;

        //MediateR-IRepositoryManager-IUnitOfWork
        public AnalyticsService(IGenericRepository<Member> memberRepository,
                                IGenericRepository<Trainer> trainerRepository,
                                IGenericRepository<Session> sessionRepository,
                                IGenericRepository<Plan> planRepository)
        {
            _memberRepository = memberRepository;
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _planRepository = planRepository;
        }
        public async Task<AnalyticsViewModels> GetAnalyticsAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;

            return new AnalyticsViewModels()
            {
                TotalMembers = await _memberRepository.CountAsync(null, ct: ct),
                ActiveMembers = await _memberRepository.CountAsync(member => member.MemberSubscriptions.Any(ms => ms.StartDate <= now && ms.EndDate > now), ct),
                ActivePlans = await _planRepository.CountAsync(plan => plan.IsActive == true, ct),
                TotalTrainers = await _trainerRepository.CountAsync(null, ct),
                UpcomingSessions = await _sessionRepository.CountAsync(session => session.StartDate > now, ct),
                OngoingSessions = await _sessionRepository.CountAsync(session => session.StartDate <= now && session.EndDate > now, ct),
                CompletedSessions = await _sessionRepository.CountAsync(session => session.EndDate < now, ct)
            };
        }
    }
}