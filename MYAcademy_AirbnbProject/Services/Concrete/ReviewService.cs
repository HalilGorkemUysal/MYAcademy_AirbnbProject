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

        public async Task<ResultReviewRatingDistributionDto> GetRatingDistributionAsync()
        {
            // Sadece puanları çek (yorum metni vs. gerekmiyor)
            var ratings = await _reviewCollection
                .Find(x => x.IsActive && x.Status == ReviewStatus.Approved)
                .Project(x => x.Rating)
                .ToListAsync();

            var total = ratings.Count;

            var result = new ResultReviewRatingDistributionDto
            {
                TotalCount = total,
                AverageRating = total == 0 ? 0 : Math.Round(ratings.Average(), 1)
            };

            for (var star = 5; star >= 1; star--)
            {
                var count = ratings.Count(x => x == star);

                result.Ratings.Add(new RatingCountDto
                {
                    Star = star,
                    Count = count,
                    Percent = total == 0 ? 0 : (int)Math.Round(count * 100.0 / total)
                });
            }

            return result;
        }

        public async Task<List<HouseRatingStatDto>> GetHouseRatingStatsAsync()
        {
            // Sadece HouseId ve Rating alanlarını çek
            var reviews = await _reviewCollection
                .Find(x => x.IsActive && x.Status == ReviewStatus.Approved)
                .Project(x => new { x.HouseId, x.Rating })
                .ToListAsync();

            return reviews
                .Where(x => !string.IsNullOrWhiteSpace(x.HouseId))
                .GroupBy(x => x.HouseId)
                .Select(g => new HouseRatingStatDto
                {
                    HouseId = g.Key,
                    AverageRating = Math.Round(g.Average(x => x.Rating), 1),
                    ReviewCount = g.Count()
                })
                .ToList();
        }

        public async Task<ResultReviewStatisticsDto> GetReviewStatisticsAsync()
        {
            var reviews = await _reviewCollection
                .Find(x => true)
                .Project(x => new { x.Rating, x.Status, x.IsActive, x.CreatedDate })
                .ToListAsync();

            var published = reviews.Where(x => x.IsActive && x.Status == ReviewStatus.Approved).ToList();
            var pending = reviews.Where(x => x.Status == ReviewStatus.Pending).ToList();
            var last30Days = DateTime.UtcNow.AddDays(-30);

            var rejectedCount = reviews.Count(x => x.Status == ReviewStatus.Rejected);
            var inactiveCount = reviews.Count(x => !x.IsActive && x.Status != ReviewStatus.Rejected);
            var positiveCount = published.Count(x => x.Rating >= 4);

            return new ResultReviewStatisticsDto
            {
                AverageRating = published.Count == 0 ? 0 : Math.Round(published.Average(x => x.Rating), 1),
                PublishedCount = published.Count,

                TotalCount = reviews.Count,
                Last30DaysCount = reviews.Count(x => x.CreatedDate >= last30Days),

                PendingCount = pending.Count,
                OldestPendingDate = pending.Count == 0 ? null : pending.Min(x => x.CreatedDate),

                RejectedCount = rejectedCount,
                InactiveCount = inactiveCount,
                HiddenCount = rejectedCount + inactiveCount,

                PositiveCount = positiveCount,
                PositiveRate = published.Count == 0 ? 0 : (int)Math.Round(positiveCount * 100.0 / published.Count)
            };
        }
    }
}
