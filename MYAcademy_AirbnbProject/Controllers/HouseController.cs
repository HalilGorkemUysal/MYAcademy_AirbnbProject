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
        private readonly IReviewService _reviewService;//Detay sayfası için gerekli.
        private readonly IMapper _mapper;

        public HouseController(IHouseService houseService, ICityService cityService, ICategoryService categoryService, IMapper mapper, IReviewService reviewService)
        {
            _houseService = houseService;
            _cityService = cityService;
            _categoryService = categoryService;
            _mapper = mapper;
            _reviewService = reviewService;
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

        public async Task<IActionResult> HouseDetail(string id)
        {
            var getByIdHouseDto = await _houseService.GetByIdHouseAsync(id);

            if (getByIdHouseDto is null)
            {
                return NotFound();
            }

            var getByIdCityDto = await _cityService.GetByIdCityAsync(getByIdHouseDto.CityId);

            var getByIdCategoryDto = await _categoryService.GetByIdCategoryAsync(getByIdHouseDto.CategoryId);

            var list = await _reviewService.GetHouseReviewsByHouseIdWithAppUsersAsync(id);

            var houseDetailDto = new HouseDetailDto
            {
                HouseId = getByIdHouseDto.HouseId,
                Title = getByIdHouseDto.Title,
                Description = getByIdHouseDto.Description,
                Address = getByIdHouseDto.Address,
                District = getByIdHouseDto.District,
                PricePerNight = getByIdHouseDto.PricePerNight,
                GuestCapacity = getByIdHouseDto.GuestCapacity,
                BedroomCount = getByIdHouseDto.BedroomCount,
                BedCount = getByIdHouseDto.BedCount,
                BathroomCount = getByIdHouseDto.BathroomCount,
                SquareMeters = getByIdHouseDto.SquareMeters,
                ImageUrl = getByIdHouseDto.ImageUrl,
                Images = getByIdHouseDto.Images,
                Amenities = getByIdHouseDto.Amenities,
                CityName = getByIdCityDto.CityName,
                CountryName = getByIdCityDto.CountryName,
                CategoryName = getByIdCategoryDto.CategoryName,

                ResultReviewWithAppUsersDtos = list
            };

            return View(houseDetailDto);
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
