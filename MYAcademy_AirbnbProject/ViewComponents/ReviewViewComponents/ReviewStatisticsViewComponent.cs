using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.ViewComponents.ReviewViewComponents
{
    public class ReviewStatisticsViewComponent : ViewComponent
    {
        private readonly IReviewService _reviewService;

        public ReviewStatisticsViewComponent(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewBag.TotalReviewCount = await _reviewService.GetTotalReviewCountAsync();
            ViewBag.AverageRating = await _reviewService.GetAverageRatingAsync();
            ViewBag.Last30DaysReview = await _reviewService.GetLast30DaysReviewCountAsync();
            return View();
        }
    }
}
