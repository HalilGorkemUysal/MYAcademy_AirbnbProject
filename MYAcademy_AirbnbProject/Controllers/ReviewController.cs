using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public IActionResult CreateReview()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateReview(CreateReviewDto createReviewDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createReviewDto);
            }

            await _reviewService.CreateReviewAsync(createReviewDto);
            
            return RedirectToAction("ReviewList");
        }

        public async Task<IActionResult> ReviewList()
        {
            var values = await _reviewService.GetAllReviewsAsync();
            return View(values);
        }

        public async Task<IActionResult> ReviewList2()
        {
            var values = await _reviewService.GetAllReviewsWithAppUsersAsync();
            return View(values);
        }

        public async Task<IActionResult> UpdateReview(string id)
        {
            var getByIdReviewDto = await _reviewService.GetByIdReviewAsync(id);

            var updateReviewDto = new UpdateReviewDto
            {
                AppUserId = getByIdReviewDto.AppUserId,
                Comment = getByIdReviewDto.Comment,
                CreatedDate = getByIdReviewDto.CreatedDate,
                HouseId = getByIdReviewDto.HouseId,
                IsActive = getByIdReviewDto.IsActive,
                Rating = getByIdReviewDto.Rating,
                ReviewId = getByIdReviewDto.ReviewId,
                Status = getByIdReviewDto.Status,
            };
            return View(updateReviewDto);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateReview(UpdateReviewDto updateReviewDto)
        {
            if (!ModelState.IsValid)
            {
                return View(updateReviewDto);
            }

            await _reviewService.UpdateReviewAsync(updateReviewDto);

            return RedirectToAction("ReviewList");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteReview(string id)
        {
            await _reviewService.DeleteReviewAsync(id);
            return RedirectToAction("ReviewList");
        }
    }
}
