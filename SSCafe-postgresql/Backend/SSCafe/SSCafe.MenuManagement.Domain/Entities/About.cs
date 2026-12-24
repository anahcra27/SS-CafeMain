using Amazon.DynamoDBv2.DataModel;

namespace SSCafe.MenuManagement.Domain.Entities
{
    [DynamoDBTable("SSCafe-Abouts")]
    public class About
    {
        [DynamoDBHashKey("Id")]
        public int Id { get; set; }

        [DynamoDBProperty("ImagePath")]
        public string? ImagePath { get; set; }

        [DynamoDBProperty("Title")]
        public string Title { get; set; } = string.Empty;

        [DynamoDBProperty("Description")]
        public string Description { get; set; } = string.Empty;
    }
}