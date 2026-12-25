
using Amazon.DynamoDBv2.DataModel;

namespace SSCafe.MenuManagement.Domain.Entities
{
    [DynamoDBTable("ArchanaSSCafe-Menus")]
    public class Menu
    {
        [DynamoDBHashKey("Id")]
        public int Id { get; set; }

        [DynamoDBProperty("MenuTitle")]
        public string MenuTitle { get; set; } = string.Empty;

        [DynamoDBProperty("Description")]
        public string Description { get; set; } = string.Empty;

        [DynamoDBProperty("Price")]
        public decimal Price { get; set; }

        [DynamoDBProperty("ImagePath")]
        public string ImagePath { get; set; } = string.Empty;
    }
}
