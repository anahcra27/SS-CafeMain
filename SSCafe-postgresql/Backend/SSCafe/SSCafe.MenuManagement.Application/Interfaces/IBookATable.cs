using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Interfaces
{
    public interface IBookATable
    {
        //IEnumerable<BookATable> GetAllBookings();
        //BookATable GetBookingById(int bookingId);
        void AddBooking(BookATable booking);
        //void UpdateBooking(BookATable booking);
        //void DeleteBooking(int bookingId);
    }
}
