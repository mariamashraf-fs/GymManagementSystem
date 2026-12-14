using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.RepositoriesContracts;
using GymManagementSystem.Services.Contracts;
using GymManagementSystem.ViewModels.MembershipViewModels;

namespace GymManagementSystem.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepository membershipRepository, IPlanRepository planRepository, IMemberRepository memberRepository, IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _planRepository = planRepository;
            _memberRepository = memberRepository;
            _mapper = mapper;
        }


        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithPlanAndMemberAsync(ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<MembershipViewModel?> GetMembershipByIdAsync(int id, CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithPlanAndMemberAsync(ct);
            var membership = memberships.FirstOrDefault(m => m.Id == id);
            return membership is null ? null : _mapper.Map<MembershipViewModel>(membership);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetAllMemberForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);

        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetAllPlanForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(plan => plan.IsActive == true, ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct)
        {
            //member exists
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId))
                return false;

            //plan exist and is active
            var plan = await _planRepository.GetByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive)
                return false;

            //startdate 

            if (model.StartDate.Date < DateTime.Today)
                return false;

            //latestEndDate 
            var latestEndDate = await _membershipRepository.GetLatestMembershipEndDate(model.MemberId, ct);

            if (latestEndDate.HasValue && model.StartDate < latestEndDate)
            {
                model.StartDate = latestEndDate.Value;

            }
            //addasync
            var membershipToCreate = new Membership()
            {
                PlanId = model.PlanId,
                MemberId = model.MemberId,
                StartDate = model.StartDate,
                EndDate = model.StartDate.AddDays(plan.DurationDays)

            };

            return await _membershipRepository.AddAsync(membershipToCreate, ct) > 0;
        }

        public async Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default)
        {
            var membership = await _membershipRepository.FirstOrDefaultAsync(ms => ms.Id == id && ms.EndDate > DateTime.Now, tracking: true, ct: ct);
            if (membership == null)
                return false;
            if (membership.StartDate > DateTime.Now)
                return await _membershipRepository.DeleteAsync(membership, ct) > 0;
            else
            {
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
                return await _membershipRepository.UpdateAsync(ct) > 0;
            }

        }

    }
}