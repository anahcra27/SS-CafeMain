using Amazon.DynamoDBv2;

namespace SSCafe.MenuManagement.Infrastructure.DynamoDB
{
    public class DynamoDBContext
    {
        public IAmazonDynamoDB Client { get; }

        public DynamoDBContext(IAmazonDynamoDB client)
        {
            Client = client;
        }
    }
}