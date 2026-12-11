using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.ViewComponents.ReviewViewComponents
{
    public class ReviewCategoryScoresViewComponent : ViewComponent
    {
        private readonly IReviewService _reviewService;
        private readonly IHouseService _houseService;
        private readonly ICategoryService _categoryService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ReviewCategoryScoresViewComponent(IReviewService reviewService, IHouseService houseService, ICategoryService categoryService, IStringLocalizer<SharedResource> localizer)
        {
            _reviewService = reviewService;
            _houseService = houseService;
            _categoryService = categoryService;
            _localizer = localizer;
        }

        public async Task<IViewComponentResult> InvokeAsync(int take = 5)
        {
            var stats = await _reviewService.GetHouseRatingStatsAsync();
            var houses = await _houseService.GetActiveHousesAsync();
            var categories = await _categoryService.GetAllCategoriesAsync();

            // Kategorisi bulunamayan evler için seçili dildeki metin
            var uncategorized = _localizer["Review.Cat.Uncategorized"].Value;

            // 1) Bütün kategorileri hesapla (kesmeden)
            var all = stats
                // Yorumları evlerle eşleştir (sadece yayındaki evler)
                .Join(houses,
                      s => s.HouseId,
                      h => h.HouseId,
                      (s, h) => new { h.CategoryId, s.AverageRating, s.ReviewCount })
                // Kategoriye göre grupla
                .GroupBy(x => x.CategoryId)
                .Select(g =>
                {
                    var reviewCount = g.Sum(x => x.ReviewCount);

                    return new ResultCategoryScoreDto
                    {
                        CategoryId = g.Key,
                        CategoryName = categories.FirstOrDefault(c => c.CategoryId == g.Key)?.CategoryName ?? uncategorized,
                        // Ağırlıklı ortalama: çok yorumlu ev, ortalamayı daha çok etkiler
                        AverageRating = reviewCount == 0 ? 0 : Math.Round(g.Sum(x => x.AverageRating * x.ReviewCount) / reviewCount, 1),
                        ReviewCount = reviewCount,
                        HouseCount = g.Count()
                    };
                })
                .OrderByDescending(x => x.AverageRating)
                .ThenByDescending(x => x.ReviewCount)
                .ToList();

            // 2) En düşük kategori TAM listeden seçilir (ilk 5'in dışında kalsa bile)
            ViewData["Lowest"] = all.Count > 1 ? all.Last() : null;

            // 3) Ekranda sadece ilk 'take' kadar kategori gösterilir
            return View(all.Take(take).ToList());
        }
    }
}