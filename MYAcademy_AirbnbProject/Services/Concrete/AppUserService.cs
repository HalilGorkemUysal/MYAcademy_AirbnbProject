using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.AppUserDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class AppUserService : IAppUserService
    {
        private readonly IMongoCollection<AppUser> _collection;
        private readonly IMapper _mapper;
        public AppUserService(IOptions<MongoDbSettings> options, IMapper mapper)
        {
            _mapper = mapper;
            var stngs = options.Value;

            var client = new MongoClient(stngs.ConnectionString);
            var db = client.GetDatabase(stngs.DatabaseName);
            _collection = db.GetCollection<AppUser>(stngs.AppUserCollectionName);
        }
        public async Task CreateAppUserAsync(CreateAppUserDto createAppUserDto)
        {
            var hasher = new PasswordHasher<CreateAppUserDto>();
            var hashedPassword = hasher.HashPassword(createAppUserDto, createAppUserDto.Password);

            var appUser = _mapper.Map<AppUser>(createAppUserDto);
            appUser.PasswordHash = hashedPassword;

            await _collection.InsertOneAsync(appUser);
        }
    }
}
