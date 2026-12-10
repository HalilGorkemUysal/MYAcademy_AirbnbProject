using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Services.Concrete;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly IHouseService _houseService;
        private readonly ICityService _cityService;
        private readonly ICategoryService _categoryService;

        public ReviewController(IReviewService reviewService, IHouseService houseService,
                        ICityService cityService, ICategoryService categoryService)
        {
            _reviewService = reviewService;
            _houseService = houseService;
            _cityService = cityService;
            _categoryService = categoryService;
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
        public async Task<IActionResult> ReviewPreview(string id)
        {
            var review = await _reviewService.GetReviewWithAppUserByIdAsync(id);

            if (review is null)
            {
                return NotFound();
            }

            var house = await _houseService.GetByIdHouseAsync(review.HouseId);

            var city = house is null ? null : await _cityService.GetByIdCityAsync(house.CityId);
            var category = house is null ? null : await _categoryService.GetByIdCategoryAsync(house.CategoryId);

            var reviewPreviewDto = new ReviewPreviewDto
            {
                Review = review,
                House = house,
                CityName = city?.CityName ?? "",
                CountryName = city?.CountryName ?? "",
                CategoryName = category?.CategoryName ?? "Kategorisiz"
            };

            return PartialView("ReviewPreview", reviewPreviewDto);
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
