using AutoMapper;
using MVC2.Entities;
using MVC2.Entities.Enums;
using MVC2.ViewModels.MembershipViews;
using MVC2.ViewModels.MemberViews;
using MVC2.ViewModels.SessionViews;
using MVC2.ViewModels.TrainerViews;

namespace MVC2.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMembership();
            MapTrainer();
            MapSession();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));
            //D => Destination, S => Source
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNum} - {S.Address.Street} - {S.Address.City}"))
                .ForMember(D => D.DateOfBirth, opt => opt.MapFrom(S => S.DateOfBirth.ToString()))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().Plans.Name : null))
                .ForMember(D => D.MembershipStatus, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().Status : null))
                .ForMember(D => D.MembershipStartDate, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().StartDate.ToString() : null))
                .ForMember(D => D.MembershipEndDate, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().EndDate.ToString() : null));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNum))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.City));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Address()
                {
                    BuildingNum = S.BuildingNumber,
                    Street = S.Street,
                    City = S.City
                }));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNum = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdatedAt = DateTime.Now;
                });
        }

        private void MapMembership()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(D => D.MemberName, opt => opt.MapFrom(S => S.Members.Name))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plans.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
             
        }

        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNum} - {S.Address.Street} - {S.Address.City}"))
                .ForMember(D => D.Speciality, opt => opt.MapFrom(S => S.Speciality.ToString()));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNum} - {S.Address.Street} - {S.Address.City}"))
                .ForMember(D => D.DateOfBirth, opt => opt.MapFrom(S => S.DateOfBirth.ToString()))
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));

            CreateMap<CreateTrainerViewModel, Trainer>()
               .ForMember(D => D.Address, opt => opt.MapFrom(S => new Address()
               {
                   BuildingNum = S.BuildingNumber,
                   Street = S.Street,
                   City = S.City
               }));

            CreateMap<Trainer, UpdateTrainerViewModel>()
               .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNum))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.City))
                .ForMember(D => D.Speciality, opt => opt.MapFrom(S => S.Speciality.ToString()));


            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNum = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.Speciality = src.Speciality;
                    dest.UpdatedAt = DateTime.Now;
                });
        }

        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(D => D.Status, opt => opt.MapFrom(S =>
                            DateTime.Now < S.StartDate
                            ? SessionStatus.Upcoming
                            : DateTime.Now <= S.EndDate
                            ? SessionStatus.Ongoing
                            : SessionStatus.Completed))
                .ForMember(D => D.Duration, opt => opt.MapFrom(S => S.EndDate - S.StartDate))
                .ForMember(D => D.TrainerName,opt => opt.MapFrom(S => S.Trainer.Name));

            CreateMap<Session, SessionDetailsViewModel>()
               .IncludeBase<Session, SessionViewModel>(); ;
            CreateMap<SessionDetailsViewModel, Session>();

            CreateMap<Trainer, TrainerSelectListViewModel>();
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Session, EditSessionViewModel>();
            CreateMap<EditSessionViewModel, Session>();



        }
    }
}
