using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllReviewsAsync();
        Task CreateReviewAsync(CreateReviewDto createReviewDto);
        Task<bool> ChangeReviewStatusAsync(string id, ReviewStatus status);
        Task<List<ResultReviewWithAppUsersDto>> GetAllReviewsWithAppUsersAsync();
        Task<List<ResultReviewWithAppUsersDto>> GetHouseReviewsByHouseIdWithAppUsersAsync(string id);
        Task<ResultReviewWithAppUsersDto?> GetReviewWithAppUserByIdAsync(string id);
        Task<ResultReviewRatingDistributionDto> GetRatingDistributionAsync();
        Task<List<HouseRatingStatDto>> GetHouseRatingStatsAsync();
        Task<ResultReviewStatisticsDto> GetReviewStatisticsAsync();

    }
}
