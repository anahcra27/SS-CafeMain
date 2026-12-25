
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Interfaces
{
    public interface IBookATable
    {
        Task<List<BookATable>> GetAllBookingsAsync();

        Task<BookATable?> GetBookingByIdAsync(int bookingId);

        Task AddBookingAsync(BookATable booking);

        Task UpdateBookingAsync(BookATable booking);

        Task DeleteBookingAsync(int bookingId);
    }
}
