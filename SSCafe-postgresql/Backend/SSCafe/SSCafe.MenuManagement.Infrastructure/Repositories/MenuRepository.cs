
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.DynamoDB;
using System.Globalization;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class MenuRepository : IMenu
    {
        private readonly IAmazonDynamoDB _dynamoDB;
        private readonly DynamoDBIdGenerator _idGenerator;

        private const string TableName = "ArchanaSSCafe-Menus";

        public MenuRepository(
            IAmazonDynamoDB dynamoDB,
            DynamoDBIdGenerator idGenerator)
        {
            _dynamoDB = dynamoDB;
            _idGenerator = idGenerator;
        }

        public async Task<List<Menu>> GetAllMenusAsync()
        {
            var menus = new List<Menu>();
            Dictionary<string, AttributeValue>? lastKey = null;

            do
            {
                var request = new ScanRequest
                {
                    TableName = TableName,
                    ExclusiveStartKey = lastKey
                };

                var response = await _dynamoDB.ScanAsync(request);
                menus.AddRange(response.Items.Select(MapToMenu));
                lastKey = response.LastEvaluatedKey;

            } while (lastKey != null && lastKey.Count > 0);

            return menus;
        }

        public async Task<Menu?> GetMenuByIdAsync(int menuId)
        {
            var request = new GetItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue
                    {
                        N = menuId.ToString(CultureInfo.InvariantCulture)
                    }
                }
            };

            var response = await _dynamoDB.GetItemAsync(request);

            if (response.Item == null || response.Item.Count == 0)
                return null;

            return MapToMenu(response.Item);
        }

        public async Task AddMenuAsync(Menu menu)
        {
            menu.Id = await _idGenerator.GenerateIdAsync("Menus");

            var request = new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(menu),
                ConditionExpression = "attribute_not_exists(Id)"
            };

            await _dynamoDB.PutItemAsync(request);
        }

        public async Task UpdateMenuAsync(Menu menu)
        {
            var existing = await GetMenuByIdAsync(menu.Id);

            if (existing == null)
                throw new KeyNotFoundException(
                    $"Menu with ID {menu.Id} not found.");

            var request = new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(menu)
            };

            await _dynamoDB.PutItemAsync(request);
        }

        public async Task DeleteMenuAsync(int menuId)
        {
            var existing = await GetMenuByIdAsync(menuId);

            if (existing == null)
                throw new KeyNotFoundException(
                    $"Menu with ID {menuId} not found.");

            var request = new DeleteItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue
                    {
                        N = menuId.ToString(CultureInfo.InvariantCulture)
                    }
                }
            };

            await _dynamoDB.DeleteItemAsync(request);
        }

        private static Dictionary<string, AttributeValue> MapToItem(Menu menu)
        {
            return new Dictionary<string, AttributeValue>
            {
                ["Id"] = new AttributeValue
                {
                    N = menu.Id.ToString(CultureInfo.InvariantCulture)
                },
                ["MenuTitle"] = new AttributeValue { S = menu.MenuTitle ?? string.Empty },
                ["Description"] = new AttributeValue { S = menu.Description ?? string.Empty },
                ["Price"] = new AttributeValue
                {
                    N = menu.Price.ToString(CultureInfo.InvariantCulture)
                },
                ["ImagePath"] = new AttributeValue { S = menu.ImagePath ?? string.Empty }
            };
        }

        private static Menu MapToMenu(Dictionary<string, AttributeValue> item)
        {
            return new Menu
            {
                Id = int.Parse(item["Id"].N, CultureInfo.InvariantCulture),
                MenuTitle = item.TryGetValue("MenuTitle", out var title) ? title.S : string.Empty,
                Description = item.TryGetValue("Description", out var description) ? description.S : string.Empty,
                Price = item.TryGetValue("Price", out var price)
                    ? decimal.Parse(price.N, CultureInfo.InvariantCulture)
                    : 0,
                ImagePath = item.TryGetValue("ImagePath", out var image) ? image.S : string.Empty
            };
        }
    }
}
