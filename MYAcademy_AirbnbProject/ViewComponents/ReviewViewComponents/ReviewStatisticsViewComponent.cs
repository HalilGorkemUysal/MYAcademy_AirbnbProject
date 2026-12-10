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
            var values = await _reviewService.GetReviewStatisticsAsync();
            return View(values);
        }
    }
}
