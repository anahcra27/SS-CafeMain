
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.DynamoDB;
using System.Globalization;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class HeroBannerRepository : IHeroBanner
    {
        private readonly IAmazonDynamoDB _dynamoDB;
        private readonly DynamoDBIdGenerator _idGenerator;

        private const string TableName = "ArchanaSSCafe-HeroBanners";

        public HeroBannerRepository(
            IAmazonDynamoDB dynamoDB,
            DynamoDBIdGenerator idGenerator)
        {
            _dynamoDB = dynamoDB;
            _idGenerator = idGenerator;
        }

        public async Task<List<HeroBanner>> GetAllHeroBannersAsync()
        {
            var banners = new List<HeroBanner>();
            Dictionary<string, AttributeValue>? lastKey = null;

            do
            {
                var request = new ScanRequest
                {
                    TableName = TableName,
                    ExclusiveStartKey = lastKey
                };

                var response = await _dynamoDB.ScanAsync(request);
                banners.AddRange(response.Items.Select(MapToHeroBanner));
                lastKey = response.LastEvaluatedKey;

            } while (lastKey != null && lastKey.Count > 0);

            return banners;
        }

        public async Task<HeroBanner?> GetHeroBannerByIdAsync(int heroBannerId)
        {
            var request = new GetItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue
                    {
                        N = heroBannerId.ToString(CultureInfo.InvariantCulture)
                    }
                }
            };

            var response = await _dynamoDB.GetItemAsync(request);

            if (response.Item == null || response.Item.Count == 0)
                return null;

            return MapToHeroBanner(response.Item);
        }

        public async Task AddHeroBannerAsync(HeroBanner heroBanner)
        {
            heroBanner.Id = await _idGenerator.GenerateIdAsync("HeroBanners");

            var request = new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(heroBanner),
                ConditionExpression = "attribute_not_exists(Id)"
            };

            await _dynamoDB.PutItemAsync(request);
        }

        public async Task UpdateHeroBannerAsync(HeroBanner heroBanner)
        {
            var existing = await GetHeroBannerByIdAsync(heroBanner.Id);

            if (existing == null)
                throw new KeyNotFoundException(
                    $"Hero banner with ID {heroBanner.Id} not found.");

            var request = new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(heroBanner)
            };

            await _dynamoDB.PutItemAsync(request);
        }

        public async Task DeleteHeroBannerAsync(int heroBannerId)
        {
            var existing = await GetHeroBannerByIdAsync(heroBannerId);

            if (existing == null)
                throw new KeyNotFoundException(
                    $"Hero banner with ID {heroBannerId} not found.");

            var request = new DeleteItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue
                    {
                        N = heroBannerId.ToString(CultureInfo.InvariantCulture)
                    }
                }
            };

            await _dynamoDB.DeleteItemAsync(request);
        }

        private static Dictionary<string, AttributeValue> MapToItem(
            HeroBanner banner)
        {
            return new Dictionary<string, AttributeValue>
            {
                ["Id"] = new AttributeValue
                {
                    N = banner.Id.ToString(CultureInfo.InvariantCulture)
                },
                ["Title"] = new AttributeValue { S = banner.Title ?? string.Empty },
                ["Description"] = new AttributeValue { S = banner.Description ?? string.Empty },
                ["BgImagePath"] = new AttributeValue { S = banner.BgImagePath ?? string.Empty },
                ["ImagePath1"] = new AttributeValue { S = banner.ImagePath1 ?? string.Empty },
                ["ImagePath2"] = new AttributeValue { S = banner.ImagePath2 ?? string.Empty },
                ["ImagePath3"] = new AttributeValue { S = banner.ImagePath3 ?? string.Empty }
            };
        }

        private static HeroBanner MapToHeroBanner(
            Dictionary<string, AttributeValue> item)
        {
            return new HeroBanner
            {
                Id = int.Parse(item["Id"].N, CultureInfo.InvariantCulture),
                Title = item.TryGetValue("Title", out var title) ? title.S : string.Empty,
                Description = item.TryGetValue("Description", out var description) ? description.S : string.Empty,
                BgImagePath = item.TryGetValue("BgImagePath", out var bgImage) ? bgImage.S : string.Empty,
                ImagePath1 = item.TryGetValue("ImagePath1", out var image1) ? image1.S : string.Empty,
                ImagePath2 = item.TryGetValue("ImagePath2", out var image2) ? image2.S : string.Empty,
                ImagePath3 = item.TryGetValue("ImagePath3", out var image3) ? image3.S : string.Empty
            };
        }
    }
}
