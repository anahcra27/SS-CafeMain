
using Amazon.DynamoDBv2.DataModel;

namespace SSCafe.MenuManagement.Domain.Entities
{
    [DynamoDBTable("ArchanaSSCafe-Reviews")]
    public class Review
    {
        [DynamoDBHashKey("Id")]
        public int Id { get; set; }

        [DynamoDBProperty("UserName")]
        public string UserName { get; set; } = string.Empty;

        [DynamoDBProperty("UserImagePath")]
        public string UserImagePath { get; set; } = string.Empty;

        [DynamoDBProperty("Comment")]
        public string Comment { get; set; } = string.Empty;

        [DynamoDBProperty("Rating")]
        public int Rating { get; set; }
    }
}
