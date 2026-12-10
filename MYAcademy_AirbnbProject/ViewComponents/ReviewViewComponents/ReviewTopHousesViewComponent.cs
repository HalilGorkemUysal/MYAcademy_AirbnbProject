using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.ViewComponents.ReviewViewComponents
{
    public class ReviewTopHousesViewComponent : ViewComponent
    {
        private readonly IReviewService _reviewService;
        private readonly IHouseService _houseService;
        private readonly ICityService _cityService;

        public ReviewTopHousesViewComponent(IReviewService reviewService, IHouseService houseService, ICityService cityService)
        {
            _reviewService = reviewService;
            _houseService = houseService;
            _cityService = cityService;
        }

        public async Task<IViewComponentResult> InvokeAsync(int take = 5, int minReviews = 1)
        {
            var stats = await _reviewService.GetHouseRatingStatsAsync();
            var houses = await _houseService.GetActiveHousesAsync();
            var cities = await _cityService.GetAllCitiesAsync();

            var values = stats
                .Where(s => s.ReviewCount >= minReviews)
                .Join(houses,
                      s => s.HouseId,
                      h => h.HouseId,
                      (s, h) => new ResultTopHouseDto
                      {
                          HouseId = h.HouseId,
                          Title = h.Title,
                          CityName = cities.FirstOrDefault(c => c.CityId == h.CityId)?.CityName ?? "—",
                          AverageRating = s.AverageRating,
                          ReviewCount = s.ReviewCount
                      })
                .OrderByDescending(x => x.AverageRating)
                .ThenByDescending(x => x.ReviewCount)
                .Take(take)
                .ToList();

            return View(values);
        }
    }
}
