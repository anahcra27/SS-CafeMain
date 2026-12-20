using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.Data;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class BookATableRepository : IBookATable
    {
        private readonly AppDbContext _context;
        public BookATableRepository(AppDbContext context)
        {
            _context = context;
        }
        public void AddBooking(BookATable booking)
        {
            _context.BookATables.Add(booking);
            _context.SaveChanges();
        }
    }
}
