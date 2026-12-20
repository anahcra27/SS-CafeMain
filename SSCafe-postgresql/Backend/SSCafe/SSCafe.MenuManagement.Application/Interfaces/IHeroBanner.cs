using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Interfaces
{
    public interface IHeroBanner
    {
        IEnumerable<HeroBanner> GetAllHeroBanners();
        HeroBanner GetHeroBannerById(int heroBannerId);
        void AddHeroBanner(HeroBanner heroBanner);
        void UpdateHeroBanner(HeroBanner heroBanner);
        void DeleteHeroBanner(int heroBannerId);
    }
}
