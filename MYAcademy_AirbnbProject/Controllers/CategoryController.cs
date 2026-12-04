using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.CategoryDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createCategoryDto);
            }

            await _categoryService.CreateCategoryAsync(createCategoryDto);
            return RedirectToAction("CategoryList");
        }

        public async Task<IActionResult> CategoryList()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return View(categories);
        }


        public async Task<IActionResult> UpdateCategory(string id)
        {
            var getByIdCategoryDto = await _categoryService.GetByIdCategoryAsync(id);

            var updateCategoryDto = new UpdateCategoryDto
            {
                CategoryId = getByIdCategoryDto.CategoryId,
                CategoryName = getByIdCategoryDto.CategoryName,
                Description = getByIdCategoryDto.Description,
                Icon = getByIdCategoryDto.Icon,
                IsActive = getByIdCategoryDto.IsActive
            };

            return View(updateCategoryDto);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto)
        {
            if (!ModelState.IsValid)
            {
                return View(updateCategoryDto);
            }

            await _categoryService.UpdateCategoryAsync(updateCategoryDto);

            return RedirectToAction("CategoryList");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteCategory(string id)
        {
            await _categoryService.DeleteCategoryAsync(id);
            return RedirectToAction("CategoryList");
        }


    }
}
