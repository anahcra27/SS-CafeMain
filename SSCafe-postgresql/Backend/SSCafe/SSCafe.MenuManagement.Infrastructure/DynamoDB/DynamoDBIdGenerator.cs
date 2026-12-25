
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

namespace SSCafe.MenuManagement.Infrastructure.DynamoDB
{
    public class DynamoDBIdGenerator
    {
        private readonly IAmazonDynamoDB _dynamoDB;

        public DynamoDBIdGenerator(IAmazonDynamoDB dynamoDB)
        {
            _dynamoDB = dynamoDB;
        }

        public async Task<int> GenerateIdAsync(string entity)
        {
            var request = new UpdateItemRequest
            {
                TableName = "ArchanaSSCafe-Counters",

                Key = new Dictionary<string, AttributeValue>
                {
                    ["Entity"] = new AttributeValue
                    {
                        S = entity
                    }
                },

                UpdateExpression = "ADD CurrentValue :increment",

                ExpressionAttributeValues =
                    new Dictionary<string, AttributeValue>
                    {
                        [":increment"] = new AttributeValue
                        {
                            N = "1"
                        }
                    },

                ReturnValues = ReturnValue.UPDATED_NEW
            };

            var response = await _dynamoDB.UpdateItemAsync(request);

            return int.Parse(
                response.Attributes["CurrentValue"].N
            );
        }
    }
}
