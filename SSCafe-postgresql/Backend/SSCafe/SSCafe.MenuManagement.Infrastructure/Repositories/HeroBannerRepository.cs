using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.Data;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class HeroBannerRepository : IHeroBanner
    {
        private readonly AppDbContext _context;
        public HeroBannerRepository(AppDbContext context)
        {
            _context = context;
        }
        public void AddHeroBanner(HeroBanner heroBanner)
        {
            _context.HeroBanners.Add(heroBanner);
            _context.SaveChanges();
        }
        public IEnumerable<HeroBanner> GetAllHeroBanners()
        {
            return _context.HeroBanners.ToList();
        }
        public HeroBanner GetHeroBannerById(int heroBannerId)
        {
            return _context.HeroBanners.Find(heroBannerId);
        }
        public void UpdateHeroBanner(HeroBanner heroBanner)
        {
            _context.HeroBanners.Update(heroBanner);
            _context.SaveChanges();
        }
        public void DeleteHeroBanner(int heroBannerId)
        {
            var heroBanner = _context.HeroBanners.Find(heroBannerId);
            if (heroBanner != null)
            {
                _context.HeroBanners.Remove(heroBanner);
                _context.SaveChanges();
            }
        }
    }
}
