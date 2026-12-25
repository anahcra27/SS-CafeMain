
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class BookATableService
    {
        private readonly IBookATable _bookATable;

        public BookATableService(IBookATable bookATable)
        {
            _bookATable = bookATable;
        }

        public async Task AddBookingAsync(BookATableDto booking)
        {
            var newBooking = new BookATable
            {
                Name = booking.Name,
                Email = booking.Email,
                PhoneNumber = booking.PhoneNumber,
                Message = booking.Message
            };

            await _bookATable.AddBookingAsync(newBooking);
        }
    }
}
