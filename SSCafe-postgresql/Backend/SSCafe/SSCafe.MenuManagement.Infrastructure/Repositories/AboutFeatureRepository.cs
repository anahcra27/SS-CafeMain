using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.Data;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class AboutFeatureRepository : IAboutFeature
    {
        private readonly AppDbContext _context;
        public AboutFeatureRepository(AppDbContext context)
        {
            _context = context;
        }
        public void AddAboutFeature(AboutFeature aboutFeature)
        {
            _context.AboutFeatures.Add(aboutFeature);
            _context.SaveChanges();
        }
        public IEnumerable<AboutFeature> GetAllAboutFeatures()
        {
            return _context.AboutFeatures.ToList();
        }
        public AboutFeature GetAboutFeatureById(int aboutFeatureId)
        {
            return _context.AboutFeatures.Find(aboutFeatureId);
        }
        public void UpdateAboutFeature(AboutFeature aboutFeature)
        {
            _context.AboutFeatures.Update(aboutFeature);
            _context.SaveChanges();
        }
        public void DeleteAboutFeature(int aboutFeatureId)
        {
            var aboutFeature = _context.AboutFeatures.Find(aboutFeatureId);
            if (aboutFeature != null)
            {
                _context.AboutFeatures.Remove(aboutFeature);
                _context.SaveChanges();
            }
        }
    }
}
