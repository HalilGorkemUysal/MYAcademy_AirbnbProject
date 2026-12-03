using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;
using static MongoDB.Driver.WriteConcern;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReviewService : IReviewService
    {
        private readonly IMongoCollection<Review> _collection;
        private readonly IMapper _mapper;

        public ReviewService(IMapper mapper, IOptions<MongoDbSettings> options)
        {
            _mapper = mapper;
            var stngs = options.Value;

            var client = new MongoClient(stngs.ConnectionString);
            var db = client.GetDatabase(stngs.DatabaseName);
            _collection = db.GetCollection<Review>(stngs.ReviewCollectionName);

        }

        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var value = _mapper.Map<Review>(createReviewDto);

            await _collection.InsertOneAsync(value);
        }

        public async Task DeleteReviewAsync(string id)
        {
            await _collection.DeleteOneAsync(x => x.ReviewId == id);
        }

        public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var values = await _collection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }

        public async Task<double> GetAverageRatingAsync()
        {
            var values = await _collection.Find(x => x.IsActive == true && x.Status == "Onaylandı").ToListAsync();

            return Math.Round(values.Average(x => x.Rating), 1);
        }

        public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
        {
            var value = await _collection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReviewDto>(value);
        }

        public async Task<long> GetLast30DaysReviewCountAsync()
        {
            var last30Days = DateTime.UtcNow.AddDays(-30);
            return await _collection.CountDocumentsAsync(x => x.CreatedDate == last30Days);
        }

        public async Task<long> GetPublishedReviewCountAsync()
        {
            return await _collection.CountDocumentsAsync(x => x.IsActive == true && x.Status=="Onaylandı");
        }

        public async Task<long> GetTotalReviewCountAsync()
        {
            return await _collection.CountDocumentsAsync(x =>true);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var value = _mapper.Map<Review>(updateReviewDto);
            await _collection.FindOneAndReplaceAsync(x => x.ReviewId == updateReviewDto.ReviewId, value);
        }
    }
}
