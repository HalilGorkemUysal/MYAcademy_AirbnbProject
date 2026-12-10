namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class ResultReviewRatingDistributionDto
    {
        public double AverageRating { get; set; }
        public int TotalCount { get; set; }
        public List<RatingCountDto> Ratings { get; set; } = new();
    }
}
