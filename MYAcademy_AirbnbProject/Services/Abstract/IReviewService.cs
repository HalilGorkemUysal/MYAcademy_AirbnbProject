using MYAcademy_AirbnbProject.Dtos.CityDtos;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllReviewsAsync();
        Task<GetByIdReviewDto> GetByIdReviewAsync(string id);
        Task CreateReviewAsync(CreateReviewDto createReviewDto);
        Task DeleteReviewAsync(string id);
        Task UpdateReviewAsync(UpdateReviewDto updateReviewDto);
        Task<double> GetAverageRatingAsync();
        Task<long> GetPublishedReviewCountAsync();
        Task<long> GetTotalReviewCountAsync();
        Task<long> GetLast30DaysReviewCountAsync();

        Task<List<ResultReviewWithAppUsersDto>> GetAllReviewsWithAppUsersAsync();

    }
}
