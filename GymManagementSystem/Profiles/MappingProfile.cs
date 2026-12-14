using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MembershipViewModels;
using GymManagementSystem.ViewModels.MemberViewModels;
using GymManagementSystem.ViewModels.SessionViewModels;
using GymManagementSystem.ViewModels.TrainerViewModels;
using Microsoft.Extensions.Options;
using System.Security.Policy;
using Member = GymManagementSystem.Entities.Member;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMethod();
            MapTrainer();
            MapMembership();
            MapSession();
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


            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<Member, UpdateMemberViewModel>()
               .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.BuildingNumber))
               .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City))
               .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street));

            CreateMap<UpdateMemberViewModel, Member>().AfterMap((src, dest) =>
            {
                dest.Address.City = src.City;
                dest.Address.BuildingNumber = src.BuildingNumber;
                dest.Address.Street = src.Street;
            }
            );

        }

        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Speciality, options => options.MapFrom(src => src.Specialities.ToString()))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber}-{src.Address.Street}-{src.Address.City}"));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Speciality, options => options.MapFrom(src => src.Specialities.ToString()))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber}-{src.Address.Street}-{src.Address.City}"))
                .ForMember(dest => dest.DOB, options => options.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.HiringDate, options => options.MapFrom(src => src.HireDate.ToShortDateString()));

            CreateMap<CreateTrainerViewModel, Trainer>()
                // Map Speciality (singular in ViewModel) to Specialities (plural in Entity)
                .ForMember(dest => dest.Specialities, options => options.MapFrom(src => src.Speciality))
                // Set default HireDate when creating a trainer
                .ForMember(dest => dest.HireDate, options => options.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<Trainer, TrainerEditViewModel>()
                // Map Specialities (plural in Entity) back to Speciality (singular in ViewModel)
                .ForMember(dest => dest.Speciality, options => options.MapFrom(src => src.Specialities))
                .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City));

            CreateMap<TrainerEditViewModel, Trainer>()
                // Update Specialities when editing a trainer
                .ForMember(dest => dest.Specialities, options => options.MapFrom(src => src.Speciality))
                .AfterMap((src, dest) =>
                {
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.Address.BuildingNumber = src.BuildingNumber;
                });
        }

        private void MapMembership()
        {
            CreateMap<Membership, MembershipViewModel>();
            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }

        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>()
                    .ForMember(dest => dest.TrainerSpecialty, opt => opt.MapFrom(src => src.Trainer.Specialities.ToString()));

            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Session, UpdateSessionViewModel>().ReverseMap();
        }
    }
}