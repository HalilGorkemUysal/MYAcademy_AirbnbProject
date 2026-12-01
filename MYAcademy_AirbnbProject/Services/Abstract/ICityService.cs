using MYAcademy_AirbnbProject.Dtos.CategoryDtos;
using MYAcademy_AirbnbProject.Dtos.CityDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface ICityService 
    {
        Task<List<ResultCityDto>> GetAllCitiesAsync();
        Task<GetByIdCityDto> GetByIdCityAsync(string id);
        Task CreateCityAsync(CreateCityDto createCityDto);
        Task DeleteCityAsync(string id);
        Task UpdateCityAsync(UpdateCityDto updateCityDto);
    }
}
