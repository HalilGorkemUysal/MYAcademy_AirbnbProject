using AutoMapper;
using MYAcademy_AirbnbProject.Dtos.AppUserDtos;
using MYAcademy_AirbnbProject.Dtos.CategoryDtos;
using MYAcademy_AirbnbProject.Dtos.CityDtos;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;

namespace MYAcademy_AirbnbProject.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            CreateMap<ResultCategoryDto, Category>().ReverseMap();
            CreateMap<GetByIdCategoryDto, Category>().ReverseMap();
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();

            CreateMap<ResultHouseDto, House>().ReverseMap();
            CreateMap<GetByIdHouseDto, House>().ReverseMap();
            CreateMap<CreateHouseDto, House>();
            CreateMap<UpdateHouseDto, House>();
            CreateMap<GetByIdHouseDto, UpdateHouseDto>();

            CreateMap<ResultCityDto, City>().ReverseMap();
            CreateMap<GetByIdCityDto, City>().ReverseMap();
            CreateMap<CreateCityDto, City>();
            CreateMap<UpdateCityDto, City>();

            CreateMap<ResultReviewDto, Review>().ReverseMap();
            //CreateMap<GetByIdReviewDto, Review>().ReverseMap();
            CreateMap<CreateReviewDto, Review>();
            //CreateMap<UpdateReviewDto, Review>();

            CreateMap<CreateAppUserDto, AppUser>();

            CreateMap<Review, ResultReviewWithAppUsersDto>()
                .ForMember(x => x.FirstName, opt => opt.Ignore())
                .ForMember(x => x.LastName, opt => opt.Ignore());

        }
    }
}
