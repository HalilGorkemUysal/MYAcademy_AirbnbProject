using MYAcademy_AirbnbProject.Dtos.HouseDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IHouseService
    {
        Task<List<ResultHouseDto>> GetAllHousesAsync();
        Task<List<ResultHouseDto>> GetActiveHousesAsync();
        Task<GetByIdHouseDto?> GetByIdHouseAsync(string id);
        Task CreateHouseAsync(CreateHouseDto createHouseDto);
        Task<bool> UpdateHouseAsync(UpdateHouseDto updateHouseDto);
        Task<bool> DeleteHouseAsync(string id);
        Task<bool> ChangeHouseStatusAsync(string id, bool isActive);
    }
}
