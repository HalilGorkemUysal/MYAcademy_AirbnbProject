namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class ResultTopHouseDto
    {
        public string HouseId { get; set; }
        public string Title { get; set; }
        public string CityName { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }
}
