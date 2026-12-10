using MYAcademy_AirbnbProject.Dtos.CityDtos;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllReviewsAsync();
        Task<GetByIdReviewDto> GetByIdReviewAsync(string id);
        Task CreateReviewAsync(CreateReviewDto createReviewDto);
        Task<double> GetAverageRatingAsync();
        Task<long> GetPublishedReviewCountAsync();
        Task<long> GetTotalReviewCountAsync();
        Task<long> GetLast30DaysReviewCountAsync();
        Task<bool> ChangeReviewStatusAsync(string id, ReviewStatus status);

        Task<List<ResultReviewWithAppUsersDto>> GetAllReviewsWithAppUsersAsync();

        Task<List<ResultReviewWithAppUsersDto>> GetHouseReviewsByHouseIdWithAppUsersAsync(string id);

        Task<ResultReviewWithAppUsersDto?> GetReviewWithAppUserByIdAsync(string id);

    }
}
