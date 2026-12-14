using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.Entities;
using GymManagementSystem.RepositoriesContracts;
using GymManagementSystem.Services.Contracts;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }
        public  async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);

            return _mapper.Map<IEnumerable<MemberViewModel>>(members);

            //return members.Select(m => new MemberViewModel
            //{
            //    Id = m.Id,
            //    Name = m.Name,
            //    Email = m.Email,
            //    Phone = m.Phone,
            //    Gender = m.Gender.ToString()

            //});

        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlan(int id, CancellationToken ct = default)
        {
            var memberDetails = await _memberRepository.GetMemberByIdWithCurrentOrUpcomingMembershipAsync(id, ct);

            if (memberDetails == null)
                return null;

            //var memberDetailsViewModel = new MemberDetailsViewModel
            //{
            //    Id = memberDetails.Id,
            //    Name = memberDetails.Name,
            //    Email = memberDetails.Email,
            //    Phone = memberDetails.Phone,
            //    Gender = memberDetails.Gender.ToString(),
            //    DateOfBirth = memberDetails.DateOfBirth.ToShortDateString(),
            //    Address = $"{memberDetails.Address.BuildingNumber}-{memberDetails.Address.City}-{memberDetails.Address.Street}",
            //    PlanName = memberDetails.MemberSubscriptions.FirstOrDefault()?.Plan?.Name,
            //    MembershipStartDate = memberDetails.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
            //    MembershipEndDate = memberDetails.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
            //    MembershipStatus = memberDetails.MemberSubscriptions.FirstOrDefault()?.Status,
            //};
            
                return _mapper.Map<MemberDetailsViewModel>(memberDetails);
        }
    }
}
