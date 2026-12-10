using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReviewService : IReviewService
    {
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMapper _mapper;

        public ReviewService(IMapper mapper, IOptions<MongoDbSettings> options)
        {
            _mapper = mapper;
            var stngs = options.Value;

            var client = new MongoClient(stngs.ConnectionString);
            var db = client.GetDatabase(stngs.DatabaseName);
            _reviewCollection = db.GetCollection<Review>(stngs.ReviewCollectionName);
            _appUserCollection = db.GetCollection<AppUser>(stngs.AppUserCollectionName);

        }

        public async Task<bool> ChangeReviewStatusAsync(string id, ReviewStatus status)
        {
            var update = Builders<Review>.Update.Set(x => x.Status, status);
            var result = await _reviewCollection.UpdateOneAsync(x => x.ReviewId == id, update);
            return result.MatchedCount > 0;
        }

        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var value = _mapper.Map<Review>(createReviewDto);

            await _reviewCollection.InsertOneAsync(value);
        }

        public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var values = await _reviewCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }

        public async Task<List<ResultReviewWithAppUsersDto>> GetHouseReviewsByHouseIdWithAppUsersAsync(string id)
        {
            var reviews = await _reviewCollection.Find(x => x.HouseId == id).ToListAsync();

            var resultReviewWithAppUsersDtoList = new List<ResultReviewWithAppUsersDto>();

            foreach (var item in reviews)
            {
                var resultReviewWithAppUsersDto = new ResultReviewWithAppUsersDto();

                resultReviewWithAppUsersDto.ReviewId = item.ReviewId;
                resultReviewWithAppUsersDto.HouseId = item.HouseId;
                resultReviewWithAppUsersDto.AppUserId = item.AppUserId;
                resultReviewWithAppUsersDto.Comment = item.Comment;
                resultReviewWithAppUsersDto.Rating = item.Rating;
                resultReviewWithAppUsersDto.CreatedDate = item.CreatedDate;
                resultReviewWithAppUsersDto.IsActive = item.IsActive;
                resultReviewWithAppUsersDto.Status = item.Status;

                var relatedUser = await _appUserCollection.Find(x => x.AppUserId == item.AppUserId).FirstOrDefaultAsync();

                resultReviewWithAppUsersDto.FirstName = relatedUser.FirstName;
                resultReviewWithAppUsersDto.LastName = relatedUser.LastName;

                resultReviewWithAppUsersDtoList.Add(resultReviewWithAppUsersDto);

            }

            return resultReviewWithAppUsersDtoList;
        }

        public async Task<List<ResultReviewWithAppUsersDto>> GetAllReviewsWithAppUsersAsync()
        {
            var reviews = await _reviewCollection.Find(x => true).ToListAsync();

            var userIds = reviews
                .Select(x => x.AppUserId)
                .Where(x => ObjectId.TryParse(x, out _))
                .Distinct()
                .ToList();

            var users = await _appUserCollection
                .Find(x => userIds.Contains(x.AppUserId))
                .ToListAsync();

            var values = _mapper.Map<List<ResultReviewWithAppUsersDto>>(reviews);

            foreach (var item in values)
            {
                var user = users.FirstOrDefault(x => x.AppUserId == item.AppUserId);

                item.FirstName = user?.FirstName;
                item.LastName = user?.LastName;
            }

            return values;
        }

        public async Task<ResultReviewWithAppUsersDto?> GetReviewWithAppUserByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || !ObjectId.TryParse(id, out _))
            {
                return null;
            }

            var review = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            if (review is null)
            {
                return null;
            }

            var dto = _mapper.Map<ResultReviewWithAppUsersDto>(review);

            if (ObjectId.TryParse(review.AppUserId, out _))
            {
                var user = await _appUserCollection.Find(x => x.AppUserId == review.AppUserId).FirstOrDefaultAsync();
                dto.FirstName = user?.FirstName;
                dto.LastName = user?.LastName;
            }

            return dto;
        }


        public async Task<double> GetAverageRatingAsync()
        {
            var values = await _reviewCollection
                .Find(x => x.IsActive && x.Status == ReviewStatus.Approved)
                .ToListAsync();

            return values.Count == 0 ? 0 : Math.Round(values.Average(x => x.Rating), 1);
        }

        public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
        {

            var value = await _reviewCollection.Find(x => x.ReviewId == id && x.Status == ReviewStatus.Approved).FirstOrDefaultAsync();

            return _mapper.Map<GetByIdReviewDto>(value);
        }
        public async Task<long> GetLast30DaysReviewCountAsync()
        {
            var last30Days = DateTime.UtcNow.AddDays(-30);
            return await _reviewCollection.CountDocumentsAsync(x => x.CreatedDate >= last30Days && x.CreatedDate <= DateTime.UtcNow);
        }

        public async Task<long> GetPublishedReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => x.IsActive == true && x.Status == ReviewStatus.Approved);
        }

        public async Task<long> GetTotalReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => true);
        }
    }
}
