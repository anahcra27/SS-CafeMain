
using Amazon.DynamoDBv2.DataModel;

namespace SSCafe.MenuManagement.Domain.Entities
{
    [DynamoDBTable("ArchanaSSCafe-BookATables")]
    public class BookATable
    {
        [DynamoDBHashKey("Id")]
        public int Id { get; set; }

        [DynamoDBProperty("Name")]
        public string Name { get; set; } = string.Empty;

        [DynamoDBProperty("Email")]
        public string Email { get; set; } = string.Empty;

        [DynamoDBProperty("PhoneNumber")]
        public string PhoneNumber { get; set; } = string.Empty;

        [DynamoDBProperty("Message")]
        public string Message { get; set; } = string.Empty;
    }
}
