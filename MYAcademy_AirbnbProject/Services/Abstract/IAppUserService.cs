using MYAcademy_AirbnbProject.Dtos.AppUserDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IAppUserService
    {
        Task CreateAppUserAsync(CreateAppUserDto createAppUserDto);
    }
}
