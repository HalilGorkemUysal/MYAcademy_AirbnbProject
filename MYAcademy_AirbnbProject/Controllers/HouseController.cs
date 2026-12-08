using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class HouseController : Controller
    {
        private readonly IHouseService _houseService;
        private readonly ICityService _cityService;
        private readonly ICategoryService _categoryService;
        private readonly IMapper _mapper;

        public HouseController(IHouseService houseService, ICityService cityService, ICategoryService categoryService, IMapper mapper)
        {
            _houseService = houseService;
            _cityService = cityService;
            _categoryService = categoryService;
            _mapper = mapper;
        }

        public async Task<IActionResult> HouseList()
        {
            var houses = await _houseService.GetAllHousesAsync();
            await LoadDropdownsAsync();
            return View(houses);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeHouseStatus(string id, bool isActive)
        {
            var result = await _houseService.ChangeHouseStatusAsync(id, isActive);

            if (result)
            {
                return Ok();
            }

            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteHouse(string id)
        {
            var result = await _houseService.DeleteHouseAsync(id);

            if (result)
            {
                return Ok();
            }

            return NotFound();
        }

        public async Task<IActionResult> CreateHouse()
        {
            await LoadDropdownsAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateHouse(CreateHouseDto createHouseDto)
        {
            // Boş galeri satırlarını ve tekrar eden olanakları temizle
            createHouseDto.Images = (createHouseDto.Images ?? new())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .ToList();

            createHouseDto.Amenities = (createHouseDto.Amenities ?? new())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct()
                .ToList();

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync();
                return View(createHouseDto);
            }

            await _houseService.CreateHouseAsync(createHouseDto);

            return RedirectToAction("HouseList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateHouse(string id)
        {
            var house = await _houseService.GetByIdHouseAsync(id);

            if (house is null)
            {
                return NotFound();
            }

            await LoadDropdownsAsync();

            var updateHouseDto = _mapper.Map<UpdateHouseDto>(house);
            return View(updateHouseDto);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateHouse(UpdateHouseDto updateHouseDto)
        {
            // Boş galeri satırlarını ve tekrar eden olanakları temizle
            updateHouseDto.Images = (updateHouseDto.Images ?? new())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .ToList();

            updateHouseDto.Amenities = (updateHouseDto.Amenities ?? new())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct()
                .ToList();

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync();
                return View(updateHouseDto);
            }

            var result = await _houseService.UpdateHouseAsync(updateHouseDto);

            if (!result)
            {
                return NotFound();
            }

            return RedirectToAction("HouseList");
        }

        private async Task LoadDropdownsAsync()
        {
            var cities = await _cityService.GetAllCitiesAsync();
            var categories = await _categoryService.GetAllCategoriesAsync();

            ViewBag.Cities = cities.Select(x => new SelectListItem
            {
                Text = x.CityName,
                Value = x.CityId
            }).ToList();

            ViewBag.Categories = categories.Select(x => new SelectListItem
            {
                Text = x.CategoryName,
                Value = x.CategoryId
            }).ToList();
        }
    }
}
