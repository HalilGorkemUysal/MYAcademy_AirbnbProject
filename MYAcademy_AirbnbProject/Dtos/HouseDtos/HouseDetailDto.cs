using MYAcademy_AirbnbProject.Dtos.ReviewDtos;

namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    public class HouseDetailDto
    {
        public string HouseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public string District { get; set; }
        public decimal PricePerNight { get; set; }
        public int GuestCapacity { get; set; }
        public int BedroomCount { get; set; }
        public int BedCount { get; set; }
        public int BathroomCount { get; set; }
        public int SquareMeters { get; set; }
        public string ImageUrl { get; set; }
        public List<string> Images { get; set; } = new();
        public List<string> Amenities { get; set; } = new();

        //City
        public string CityName { get; set; }
        public string CountryName { get; set; }

        //Category
        public string CategoryName { get; set; }

        //Reviews
        public List<ResultReviewWithAppUsersDto> ResultReviewWithAppUsersDtos { get; set; } = new();
    }
}
