
using Amazon.DynamoDBv2.DataModel;

namespace SSCafe.MenuManagement.Domain.Entities
{
    [DynamoDBTable("ArchanaSSCafe-HeroBanners")]
    public class HeroBanner
    {
        [DynamoDBHashKey("Id")]
        public int Id { get; set; }

        [DynamoDBProperty("Title")]
        public string Title { get; set; } = string.Empty;

        [DynamoDBProperty("Description")]
        public string Description { get; set; } = string.Empty;

        [DynamoDBProperty("BgImagePath")]
        public string BgImagePath { get; set; } = string.Empty;

        [DynamoDBProperty("ImagePath1")]
        public string ImagePath1 { get; set; } = string.Empty;

        [DynamoDBProperty("ImagePath2")]
        public string ImagePath2 { get; set; } = string.Empty;

        [DynamoDBProperty("ImagePath3")]
        public string ImagePath3 { get; set; } = string.Empty;
    }
}
