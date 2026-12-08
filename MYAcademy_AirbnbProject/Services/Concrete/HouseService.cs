using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class HouseService : IHouseService
    {
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMapper _mapper;
        public HouseService(IOptions<MongoDbSettings> settings, IMapper mapper)
        {
            _mapper = mapper;
            var stngs = settings.Value;

            var client = new MongoClient(stngs.ConnectionString);
            var database = client.GetDatabase(stngs.DatabaseName);
            _houseCollection = database.GetCollection<House>(stngs.HouseCollectionName);
        }

        public async Task<bool> ChangeHouseStatusAsync(string id, bool isActive)
        {
            var house = await _houseCollection.Find(x => x.HouseId == id).FirstOrDefaultAsync();
            if (house == null)
            {
                return false;
            }

            house.IsActive = isActive;
            var result = await _houseCollection.ReplaceOneAsync(x => x.HouseId == house.HouseId, house);

            if(result.MatchedCount > 0)
            {
                return true;
            }
            return false;
        }

        public async Task CreateHouseAsync(CreateHouseDto createHouseDto)
        {
            var house = _mapper.Map<House>(createHouseDto);
            await _houseCollection.InsertOneAsync(house);
        }

        public async Task<bool> DeleteHouseAsync(string id)
        {
            var result = await _houseCollection.DeleteOneAsync(x => x.HouseId == id);

            if (result.DeletedCount > 0)
            {
                return true;
            }

            return false;
        }

        public async Task<List<ResultHouseDto>> GetActiveHousesAsync()
        {
            var houses = await _houseCollection.Find(x => x.IsActive).ToListAsync();

            var dtoList = new List<ResultHouseDto>();

            foreach (var item in houses)
            {
                var dto = _mapper.Map<ResultHouseDto>(item);
                dtoList.Add(dto);
            }

            return dtoList;

        }

        public async Task<List<ResultHouseDto>> GetAllHousesAsync()
        {
            var houses = await _houseCollection.Find(x => true).ToListAsync();

            return _mapper.Map<List<ResultHouseDto>>(houses);
        }

        public async Task<GetByIdHouseDto?> GetByIdHouseAsync(string id)
        {
            var house = await _houseCollection.Find(x => x.HouseId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdHouseDto?>(house);
        }

        public async Task<bool> UpdateHouseAsync(UpdateHouseDto updateHouseDto)
        {
            var house = await _houseCollection.Find(x => x.HouseId == updateHouseDto.HouseId).FirstOrDefaultAsync();

            if (house is null) return false;

            var dto = _mapper.Map(updateHouseDto, house);

            var result = await _houseCollection.ReplaceOneAsync(x => x.HouseId == house.HouseId, house);

            if (result.MatchedCount > 0)
            {
                return true;
            }
            return false;
        }
    }
}
