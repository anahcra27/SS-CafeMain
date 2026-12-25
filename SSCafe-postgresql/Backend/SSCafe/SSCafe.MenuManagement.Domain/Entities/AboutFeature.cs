
using Amazon.DynamoDBv2.DataModel;

namespace SSCafe.MenuManagement.Domain.Entities
{
    [DynamoDBTable("ArchanaSSCafe-AboutFeatures")]
    public class AboutFeature
    {
        [DynamoDBHashKey("Id")]
        public int Id { get; set; }

        [DynamoDBProperty("AboutId")]
        public int AboutId { get; set; }

        [DynamoDBProperty("ImagePath")]
        public string ImagePath { get; set; } = string.Empty;

        [DynamoDBProperty("Title")]
        public string Title { get; set; } = string.Empty;

        [DynamoDBProperty("Description")]
        public string Description { get; set; } = string.Empty;
    }
}
