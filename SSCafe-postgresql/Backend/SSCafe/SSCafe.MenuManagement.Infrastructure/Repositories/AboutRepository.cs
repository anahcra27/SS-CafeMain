
using Microsoft.EntityFrameworkCore;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.Data;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class AboutRepository : IAbout
    {
        private readonly AppDbContext _context;

        public AboutRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddAbout(About about)
        {
            _context.Abouts.Add(about);
            _context.SaveChanges();
        }

        public IEnumerable<About> GetAllAbouts()
        {
            return _context.Abouts.ToList();
        }

        public About GetAboutById(int aboutId)
        {
            return _context.Abouts.Find(aboutId);
        }

        public void UpdateAbout(About about)
        {
            _context.Abouts.Update(about);
            _context.SaveChanges();
        }

        public void DeleteAbout(int aboutId)
        {
            var about = _context.Abouts.Find(aboutId);

            if (about != null)
            {
                _context.Abouts.Remove(about);
                _context.SaveChanges();
            }
        }
    }
}
