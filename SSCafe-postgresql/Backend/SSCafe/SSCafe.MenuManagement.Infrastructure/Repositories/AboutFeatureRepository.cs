
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.DynamoDB;
using System.Globalization;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class AboutFeatureRepository : IAboutFeature
    {
        private readonly IAmazonDynamoDB _dynamoDB;
        private readonly DynamoDBIdGenerator _idGenerator;

        private const string TableName = "ArchanaSSCafe-AboutFeatures";

        public AboutFeatureRepository(
            IAmazonDynamoDB dynamoDB,
            DynamoDBIdGenerator idGenerator)
        {
            _dynamoDB = dynamoDB;
            _idGenerator = idGenerator;
        }

        public async Task<List<AboutFeature>> GetAllAboutFeaturesAsync()
        {
            var features = new List<AboutFeature>();
            Dictionary<string, AttributeValue>? lastKey = null;

            do
            {
                var request = new ScanRequest
                {
                    TableName = TableName,
                    ExclusiveStartKey = lastKey
                };

                var response = await _dynamoDB.ScanAsync(request);
                features.AddRange(response.Items.Select(MapToAboutFeature));
                lastKey = response.LastEvaluatedKey;

            } while (lastKey != null && lastKey.Count > 0);

            return features;
        }

        public async Task<AboutFeature?> GetAboutFeatureByIdAsync(int aboutFeatureId)
        {
            var request = new GetItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue
                    {
                        N = aboutFeatureId.ToString(CultureInfo.InvariantCulture)
                    }
                }
            };

            var response = await _dynamoDB.GetItemAsync(request);

            if (response.Item == null || response.Item.Count == 0)
                return null;

            return MapToAboutFeature(response.Item);
        }

        public async Task AddAboutFeatureAsync(AboutFeature aboutFeature)
        {
            aboutFeature.Id = await _idGenerator.GenerateIdAsync("AboutFeatures");

            var request = new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(aboutFeature),
                ConditionExpression = "attribute_not_exists(Id)"
            };

            await _dynamoDB.PutItemAsync(request);
        }

        public async Task UpdateAboutFeatureAsync(AboutFeature aboutFeature)
        {
            var existing = await GetAboutFeatureByIdAsync(aboutFeature.Id);

            if (existing == null)
                throw new KeyNotFoundException(
                    $"About feature with ID {aboutFeature.Id} not found.");

            var request = new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(aboutFeature)
            };

            await _dynamoDB.PutItemAsync(request);
        }

        public async Task DeleteAboutFeatureAsync(int aboutFeatureId)
        {
            var existing = await GetAboutFeatureByIdAsync(aboutFeatureId);

            if (existing == null)
                throw new KeyNotFoundException(
                    $"About feature with ID {aboutFeatureId} not found.");

            var request = new DeleteItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue
                    {
                        N = aboutFeatureId.ToString(CultureInfo.InvariantCulture)
                    }
                }
            };

            await _dynamoDB.DeleteItemAsync(request);
        }

        private static Dictionary<string, AttributeValue> MapToItem(
            AboutFeature feature)
        {
            return new Dictionary<string, AttributeValue>
            {
                ["Id"] = new AttributeValue
                {
                    N = feature.Id.ToString(CultureInfo.InvariantCulture)
                },
                ["AboutId"] = new AttributeValue
                {
                    N = feature.AboutId.ToString(CultureInfo.InvariantCulture)
                },
                ["ImagePath"] = new AttributeValue
                {
                    S = feature.ImagePath ?? string.Empty
                },
                ["Title"] = new AttributeValue
                {
                    S = feature.Title ?? string.Empty
                },
                ["Description"] = new AttributeValue
                {
                    S = feature.Description ?? string.Empty
                }
            };
        }

        private static AboutFeature MapToAboutFeature(
            Dictionary<string, AttributeValue> item)
        {
            return new AboutFeature
            {
                Id = int.Parse(item["Id"].N, CultureInfo.InvariantCulture),
                AboutId = item.TryGetValue("AboutId", out var aboutId)
                    ? int.Parse(aboutId.N, CultureInfo.InvariantCulture)
                    : 0,
                ImagePath = item.TryGetValue("ImagePath", out var image)
                    ? image.S : string.Empty,
                Title = item.TryGetValue("Title", out var title)
                    ? title.S : string.Empty,
                Description = item.TryGetValue("Description", out var description)
                    ? description.S : string.Empty
            };
        }
    }
}
