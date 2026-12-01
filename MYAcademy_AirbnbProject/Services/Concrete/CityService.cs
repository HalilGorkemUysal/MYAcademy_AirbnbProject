using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.CityDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class CityService : ICityService
    {
        private readonly IMongoCollection<City> _collection;
        private readonly IMapper _mapper;
        public CityService(IOptions<MongoDbSettings> options,IMapper mapper)
        {
            _mapper = mapper;
            var stngs = options.Value;

            var client = new MongoClient(stngs.ConnectionString);
            var db = client.GetDatabase(stngs.DatabaseName);
            _collection = db.GetCollection<City>(stngs.CityCollectionName);
        }
        public async Task CreateCityAsync(CreateCityDto createCityDto)
        {
            var city = _mapper.Map<City>(createCityDto);
            await _collection.InsertOneAsync(city);
        }

        public async Task DeleteCityAsync(string id)
        {
            await _collection.DeleteOneAsync(x => x.CityId == id);
        }

        public async Task<List<ResultCityDto>> GetAllCitiesAsync()
        {
            var values = await _collection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultCityDto>>(values);
        }

        public async Task<GetByIdCityDto> GetByIdCityAsync(string id)
        {
            var value = await _collection.Find(x => x.CityId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdCityDto>(value);
        }

        public async Task UpdateCityAsync(UpdateCityDto updateCityDto)
        {
            var value = _mapper.Map<City>(updateCityDto);
            await _collection.ReplaceOneAsync(x => x.CityId == updateCityDto.CityId, value);
        }
    }
}
