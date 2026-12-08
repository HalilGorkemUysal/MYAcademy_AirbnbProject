using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.AppUserDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class AppUserController : Controller
    {
        private readonly IAppUserService _appUserService;

        public AppUserController(IAppUserService appUserService)
        {
            _appUserService = appUserService;
        }

        public IActionResult CreateAppUser()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppUser(CreateAppUserDto createAppUserDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createAppUserDto);
            }     

            await _appUserService.CreateAppUserAsync(createAppUserDto);
            return View();
        }
    }
}
