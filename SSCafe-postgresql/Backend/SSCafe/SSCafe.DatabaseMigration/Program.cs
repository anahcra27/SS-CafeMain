using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;
using Microsoft.EntityFrameworkCore;
using SSCafe.MenuManagement.Infrastructure.Data;

// PostgreSQL connection
string connectionString =
    Environment.GetEnvironmentVariable("SSCAFE_POSTGRES_CONNECTION")
    ?? throw new Exception("PostgreSQL connection string is missing.");

// AWS credentials
string accessKey =
    Environment.GetEnvironmentVariable("AWS_ACCESS_KEY")
    ?? throw new Exception("AWS access key is missing.");

string secretKey =
    Environment.GetEnvironmentVariable("AWS_SECRET_KEY")
    ?? throw new Exception("AWS secret key is missing.");

// AWS credentials
var credentials = new BasicAWSCredentials(accessKey, secretKey);

// DynamoDB connection
using var dynamoDB = new AmazonDynamoDBClient(
    credentials,
    RegionEndpoint.APSoutheast2
);

// PostgreSQL configuration
var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseNpgsql(connectionString)
    .Options;

using var dbContext = new AppDbContext(options);

try
{
    // Read About records from PostgreSQL
    var abouts = await dbContext.Abouts
        .AsNoTracking()
        .ToListAsync();

    Console.WriteLine($"PostgreSQL About records: {abouts.Count}");

    if (abouts.Count == 0)
    {
        Console.WriteLine("No About records found in PostgreSQL.");
        Console.WriteLine("Migration stopped. No DynamoDB data was changed.");
    }
    else
    {
        // Migrate About records
        foreach (var about in abouts)
        {
            var item = new Dictionary<string, AttributeValue>
            {
                ["id"] = new AttributeValue
                {
                    N = about.Id.ToString()
                },

                ["Title"] = new AttributeValue
                {
                    S = about.Title ?? ""
                },

                ["Description"] = new AttributeValue
                {
                    S = about.Description ?? ""
                }
            };

            // Preserve S3 image URL
            if (!string.IsNullOrEmpty(about.ImagePath))
            {
                item["ImagePath"] = new AttributeValue
                {
                    S = about.ImagePath
                };
            }

            try
            {
                await dynamoDB.PutItemAsync(new PutItemRequest
                {
                    TableName = "ArchanaSSCafe-Abouts",
                    Item = item,
                    ConditionExpression = "attribute_not_exists(id)"
                });

                Console.WriteLine($"Migrated About ID: {about.Id}");
            }
            catch (ConditionalCheckFailedException)
            {
                Console.WriteLine($"Skipped existing About ID: {about.Id}");
            }
        }

        // Initialize About ID counter
        int maxId = abouts.Max(a => a.Id);

        try
        {
            await dynamoDB.UpdateItemAsync(new UpdateItemRequest
            {
                TableName = "ArchanaSSCafe-Counters",

                Key = new Dictionary<string, AttributeValue>
                {
                    ["Entity"] = new AttributeValue
                    {
                        S = "Abouts"
                    }
                },

                UpdateExpression = "SET CurrentValue = :maxId",

                ConditionExpression =
                    "attribute_not_exists(CurrentValue) OR CurrentValue < :maxId",

                ExpressionAttributeValues =
                    new Dictionary<string, AttributeValue>
                    {
                        [":maxId"] = new AttributeValue
                        {
                            N = maxId.ToString()
                        }
                    }
            });

            Console.WriteLine($"About counter initialized to {maxId}");
        }
        catch (ConditionalCheckFailedException)
        {
            Console.WriteLine(
                "About counter already has an equal or higher value.");
        }

        Console.WriteLine("About data migration completed.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Migration failed: {ex}");
    Environment.ExitCode = 1;
}

Console.WriteLine("Press any key to exit...");
Console.ReadKey();