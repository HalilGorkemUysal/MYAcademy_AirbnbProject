using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.ViewComponents.ReviewViewComponents
{
    public class ReviewRatingDistributionViewComponent : ViewComponent
    {
        private readonly IReviewService _reviewService;

        public ReviewRatingDistributionViewComponent(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _reviewService.GetRatingDistributionAsync();
            return View(values);
        }
    }
}
