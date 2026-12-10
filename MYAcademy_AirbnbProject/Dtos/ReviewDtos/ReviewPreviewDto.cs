using MYAcademy_AirbnbProject.Dtos.HouseDtos;

namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class ReviewPreviewDto
    {
        public ResultReviewWithAppUsersDto Review { get; set; }
        public GetByIdHouseDto? House { get; set; }

        public string CityName { get; set; }
        public string CountryName { get; set; }
        public string CategoryName { get; set; }
    }

}
