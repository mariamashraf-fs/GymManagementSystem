using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MemberViewModels;
using System.Security.Policy;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            MapMethod();
        }

        private void MapMethod()
        {
            CreateMap<Member, MemberViewModel>();

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber}-{src.Address.Street}-{src.Address.City}"))
                .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.MemberSubscriptions.Select(ms => ms.Plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.MembershipStartDate, options => options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipEndDate, options => options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipStatus, options => options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().Status : null));
        }
    }
}
