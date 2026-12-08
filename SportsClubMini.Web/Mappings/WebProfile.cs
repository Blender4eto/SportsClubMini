using AutoMapper;
using SportsClubMini.Services.DTOs.Sports;
using SportsClubMini.Web.Models.Sports;
using SportsClubMini.Services.DTOs.SportClubs;
using SportsClubMini.Web.Models.SportClubs;
using SportsClubMini.Services.DTOs.Trainers;
using SportsClubMini.Web.Models.Trainers;
using SportsClubMini.Services.DTOs.Trainings;
using SportsClubMini.Web.Models.Trainings;

namespace SportsClubMini.Web.Mappings
{
    public class WebProfile : Profile
    {
        public WebProfile()
        {
            CreateMap<SportCreateDto, SportCreateViewModel>().ReverseMap();
            CreateMap<SportEditDto, SportEditViewModel>()
                .ForMember(model => model.SportId, options => options.Ignore())
                .ReverseMap();
            CreateMap<SportClubCreateDto, SportClubCreateViewModel>().ReverseMap();
            CreateMap<SportClubEditDto, SportClubEditViewModel>()
                .ForMember(model => model.ClubId, options => options.Ignore())
                .ReverseMap();
            CreateMap<TrainerCreateDto, TrainerCreateViewModel>().ReverseMap();
            CreateMap<TrainerEditDto, TrainerEditViewModel>()
                .ForMember(model => model.TrainerId, options => options.Ignore())
                .ReverseMap();
            CreateMap<TrainingCreateDto, TrainingCreateViewModel>().ReverseMap();
            CreateMap<TrainingEditDto, TrainingEditViewModel>()
                .ForMember(model => model.TrainingId, options => options.Ignore())
                .ReverseMap();
        }
    }
}
