namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class ResultCategoryScoreDto
    {
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public int HouseCount { get; set; }
    }
}
