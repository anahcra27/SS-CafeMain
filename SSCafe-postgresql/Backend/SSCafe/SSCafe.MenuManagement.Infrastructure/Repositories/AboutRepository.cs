
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.DynamoDB;
using System.Globalization;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class AboutRepository : IAbout
    {
        private readonly IAmazonDynamoDB _dynamoDB;
        private readonly DynamoDBIdGenerator _idGenerator;

        private const string TableName = "SSCafe-Abouts";

        public AboutRepository(
            DynamoDBContext context,
            DynamoDBIdGenerator idGenerator)
        {
            _dynamoDB = context.Client;
            _idGenerator = idGenerator;
        }

        public async Task<List<About>> GetAllAboutsAsync()
        {
            var abouts = new List<About>();
            Dictionary<string, AttributeValue>? lastKey = null;

            do
            {
                var request = new ScanRequest
                {
                    TableName = TableName,
                    ExclusiveStartKey = lastKey
                };

                var response = await _dynamoDB.ScanAsync(request);

                abouts.AddRange(response.Items.Select(MapToAbout));

                lastKey = response.LastEvaluatedKey;

            } while (lastKey != null && lastKey.Count > 0);

            return abouts;
        }

        public async Task<About?> GetAboutByIdAsync(int aboutId)
        {
            var request = new GetItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue
                    {
                        N = aboutId.ToString(CultureInfo.InvariantCulture)
                    }
                }
            };

            var response = await _dynamoDB.GetItemAsync(request);

            if (response.Item == null || response.Item.Count == 0)
            {
                return null;
            }

            return MapToAbout(response.Item);
        }

        public async Task AddAboutAsync(About about)
        {
            about.Id = await _idGenerator.GenerateIdAsync("Abouts");

            var request = new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(about),
                ConditionExpression = "attribute_not_exists(Id)"
            };

            await _dynamoDB.PutItemAsync(request);
        }

        public async Task UpdateAboutAsync(About about)
        {
            var existingAbout = await GetAboutByIdAsync(about.Id);

            if (existingAbout == null)
            {
                throw new KeyNotFoundException(
                    $"About with ID {about.Id} not found.");
            }

            var request = new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(about)
            };

            await _dynamoDB.PutItemAsync(request);
        }

        public async Task DeleteAboutAsync(int aboutId)
        {
            var existingAbout = await GetAboutByIdAsync(aboutId);

            if (existingAbout == null)
            {
                throw new KeyNotFoundException(
                    $"About with ID {aboutId} not found.");
            }

            var request = new DeleteItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue
                    {
                        N = aboutId.ToString(CultureInfo.InvariantCulture)
                    }
                }
            };

            await _dynamoDB.DeleteItemAsync(request);
        }

        private static Dictionary<string, AttributeValue> MapToItem(
            About about)
        {
            return new Dictionary<string, AttributeValue>
            {
                ["Id"] = new AttributeValue
                {
                    N = about.Id.ToString(CultureInfo.InvariantCulture)
                },

                ["ImagePath"] = new AttributeValue
                {
                    S = about.ImagePath ?? string.Empty
                },

                ["Title"] = new AttributeValue
                {
                    S = about.Title ?? string.Empty
                },

                ["Description"] = new AttributeValue
                {
                    S = about.Description ?? string.Empty
                }
            };
        }

        private static About MapToAbout(
            Dictionary<string, AttributeValue> item)
        {
            return new About
            {
                Id = int.Parse(
                    item["Id"].N,
                    CultureInfo.InvariantCulture),

                ImagePath = item.TryGetValue("ImagePath", out var image)
                    ? image.S
                    : string.Empty,

                Title = item.TryGetValue("Title", out var title)
                    ? title.S
                    : string.Empty,

                Description = item.TryGetValue("Description", out var description)
                    ? description.S
                    : string.Empty
            };
        }
    }
}