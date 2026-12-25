
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.DynamoDB;
using System.Globalization;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class ReviewRepository : IReview
    {
        private readonly IAmazonDynamoDB _dynamoDB;
        private readonly DynamoDBIdGenerator _idGenerator;

        private const string TableName = "ArchanaSSCafe-Reviews";

        public ReviewRepository(
            IAmazonDynamoDB dynamoDB,
            DynamoDBIdGenerator idGenerator)
        {
            _dynamoDB = dynamoDB;
            _idGenerator = idGenerator;
        }

        public async Task<List<Review>> GetAllReviewsAsync()
        {
            var reviews = new List<Review>();
            Dictionary<string, AttributeValue>? lastKey = null;

            do
            {
                var request = new ScanRequest
                {
                    TableName = TableName,
                    ExclusiveStartKey = lastKey
                };

                var response = await _dynamoDB.ScanAsync(request);
                reviews.AddRange(response.Items.Select(MapToReview));
                lastKey = response.LastEvaluatedKey;

            } while (lastKey != null && lastKey.Count > 0);

            return reviews;
        }

        public async Task<Review?> GetReviewByIdAsync(int reviewId)
        {
            var request = new GetItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue
                    {
                        N = reviewId.ToString(CultureInfo.InvariantCulture)
                    }
                }
            };

            var response = await _dynamoDB.GetItemAsync(request);

            if (response.Item == null || response.Item.Count == 0)
                return null;

            return MapToReview(response.Item);
        }

        public async Task AddReviewAsync(Review review)
        {
            review.Id = await _idGenerator.GenerateIdAsync("Reviews");

            var request = new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(review),
                ConditionExpression = "attribute_not_exists(Id)"
            };

            await _dynamoDB.PutItemAsync(request);
        }

        public async Task UpdateReviewAsync(Review review)
        {
            var existing = await GetReviewByIdAsync(review.Id);

            if (existing == null)
                throw new KeyNotFoundException(
                    $"Review with ID {review.Id} not found.");

            var request = new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(review)
            };

            await _dynamoDB.PutItemAsync(request);
        }

        public async Task DeleteReviewAsync(int reviewId)
        {
            var existing = await GetReviewByIdAsync(reviewId);

            if (existing == null)
                throw new KeyNotFoundException(
                    $"Review with ID {reviewId} not found.");

            var request = new DeleteItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue
                    {
                        N = reviewId.ToString(CultureInfo.InvariantCulture)
                    }
                }
            };

            await _dynamoDB.DeleteItemAsync(request);
        }

        private static Dictionary<string, AttributeValue> MapToItem(Review review)
        {
            return new Dictionary<string, AttributeValue>
            {
                ["Id"] = new AttributeValue
                {
                    N = review.Id.ToString(CultureInfo.InvariantCulture)
                },
                ["UserName"] = new AttributeValue { S = review.UserName ?? string.Empty },
                ["UserImagePath"] = new AttributeValue { S = review.UserImagePath ?? string.Empty },
                ["Comment"] = new AttributeValue { S = review.Comment ?? string.Empty },
                ["Rating"] = new AttributeValue
                {
                    N = review.Rating.ToString(CultureInfo.InvariantCulture)
                }
            };
        }

        private static Review MapToReview(Dictionary<string, AttributeValue> item)
        {
            return new Review
            {
                Id = int.Parse(item["Id"].N, CultureInfo.InvariantCulture),
                UserName = item.TryGetValue("UserName", out var userName) ? userName.S : string.Empty,
                UserImagePath = item.TryGetValue("UserImagePath", out var image) ? image.S : string.Empty,
                Comment = item.TryGetValue("Comment", out var comment) ? comment.S : string.Empty,
                Rating = item.TryGetValue("Rating", out var rating)
                    ? int.Parse(rating.N, CultureInfo.InvariantCulture)
                    : 0
            };
        }
    }
}
