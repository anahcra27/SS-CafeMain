
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.DynamoDB;
using System.Globalization;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class BookATableRepository : IBookATable
    {
        private readonly IAmazonDynamoDB _dynamoDB;
        private readonly DynamoDBIdGenerator _idGenerator;

        private const string TableName = "ArchanaSSCafe-BookATables";

        public BookATableRepository(
            IAmazonDynamoDB dynamoDB,
            DynamoDBIdGenerator idGenerator)
        {
            _dynamoDB = dynamoDB;
            _idGenerator = idGenerator;
        }

        public async Task<List<BookATable>> GetAllBookingsAsync()
        {
            var bookings = new List<BookATable>();
            Dictionary<string, AttributeValue>? lastKey = null;

            do
            {
                var request = new ScanRequest
                {
                    TableName = TableName,
                    ExclusiveStartKey = lastKey
                };

                var response = await _dynamoDB.ScanAsync(request);
                bookings.AddRange(response.Items.Select(MapToBooking));
                lastKey = response.LastEvaluatedKey;

            } while (lastKey != null && lastKey.Count > 0);

            return bookings;
        }

        public async Task<BookATable?> GetBookingByIdAsync(int bookingId)
        {
            var request = new GetItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue
                    {
                        N = bookingId.ToString(CultureInfo.InvariantCulture)
                    }
                }
            };

            var response = await _dynamoDB.GetItemAsync(request);

            if (response.Item == null || response.Item.Count == 0)
                return null;

            return MapToBooking(response.Item);
        }

        public async Task AddBookingAsync(BookATable booking)
        {
            booking.Id = await _idGenerator.GenerateIdAsync("BookATables");

            var request = new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(booking),
                ConditionExpression = "attribute_not_exists(Id)"
            };

            await _dynamoDB.PutItemAsync(request);
        }

        public async Task UpdateBookingAsync(BookATable booking)
        {
            var existing = await GetBookingByIdAsync(booking.Id);

            if (existing == null)
                throw new KeyNotFoundException(
                    $"Booking with ID {booking.Id} not found.");

            var request = new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(booking)
            };

            await _dynamoDB.PutItemAsync(request);
        }

        public async Task DeleteBookingAsync(int bookingId)
        {
            var existing = await GetBookingByIdAsync(bookingId);

            if (existing == null)
                throw new KeyNotFoundException(
                    $"Booking with ID {bookingId} not found.");

            var request = new DeleteItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue
                    {
                        N = bookingId.ToString(CultureInfo.InvariantCulture)
                    }
                }
            };

            await _dynamoDB.DeleteItemAsync(request);
        }

        private static Dictionary<string, AttributeValue> MapToItem(
            BookATable booking)
        {
            return new Dictionary<string, AttributeValue>
            {
                ["Id"] = new AttributeValue
                {
                    N = booking.Id.ToString(CultureInfo.InvariantCulture)
                },
                ["Name"] = new AttributeValue { S = booking.Name ?? string.Empty },
                ["Email"] = new AttributeValue { S = booking.Email ?? string.Empty },
                ["PhoneNumber"] = new AttributeValue { S = booking.PhoneNumber ?? string.Empty },
                ["Message"] = new AttributeValue { S = booking.Message ?? string.Empty }
            };
        }

        private static BookATable MapToBooking(
            Dictionary<string, AttributeValue> item)
        {
            return new BookATable
            {
                Id = int.Parse(item["Id"].N, CultureInfo.InvariantCulture),
                Name = item.TryGetValue("Name", out var name) ? name.S : string.Empty,
                Email = item.TryGetValue("Email", out var email) ? email.S : string.Empty,
                PhoneNumber = item.TryGetValue("PhoneNumber", out var phone) ? phone.S : string.Empty,
                Message = item.TryGetValue("Message", out var message) ? message.S : string.Empty
            };
        }
    }
}
