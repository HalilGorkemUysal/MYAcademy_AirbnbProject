using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.CityDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class CityController : Controller
    {
        private readonly ICityService _cityService;

        public CityController(ICityService cityService)
        {
            _cityService = cityService;
        }

        [HttpGet]
        public IActionResult CreateCity()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCity(CreateCityDto createCityDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createCityDto);
            }

            await _cityService.CreateCityAsync(createCityDto);
            return RedirectToAction("CityList");
        }

        [HttpGet]
        public async Task<IActionResult> CityList()
        {
            var cities = await _cityService.GetAllCitiesAsync();
            return View(cities);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteCity(string id)
        {
            await _cityService.DeleteCityAsync(id);
            return RedirectToAction("CityList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCity(string id)
        {
            var value = await _cityService.GetByIdCityAsync(id);
            var updateCityDto = new UpdateCityDto
            {
                CityId = value.CityId,
                CityName = value.CityName,
                CountryName = value.CountryName,
                Description = value.Description,
                ImageUrl = value.ImageUrl,
                IsActive = value.IsActive,
            };

            return View(updateCityDto);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCity(UpdateCityDto updateCityDto)
        {
            if (!ModelState.IsValid)
            {
                return View(updateCityDto);
            }

            await _cityService.UpdateCityAsync(updateCityDto);
            return RedirectToAction("CityList");
        }
    }
}
