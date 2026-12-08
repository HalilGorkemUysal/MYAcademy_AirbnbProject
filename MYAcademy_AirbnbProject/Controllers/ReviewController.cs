using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeReviewStatus(string id, ReviewStatus status)
        {
            if (string.IsNullOrWhiteSpace(id) || !Enum.IsDefined(status))
            {
                return BadRequest(new { success = false, message = "Geçersiz istek" });
            }

            var updated = await _reviewService.ChangeReviewStatusAsync(id, status);

            if (!updated)
            {
                return NotFound(new { success = false, message = "Yorum bulunamadı" });
            }

            return Json(new { success = true, status = status.ToString() });
        }

    }
}
