
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Interfaces
{
    public interface IHeroBanner
    {
        Task<List<HeroBanner>> GetAllHeroBannersAsync();

        Task<HeroBanner?> GetHeroBannerByIdAsync(int heroBannerId);

        Task AddHeroBannerAsync(HeroBanner heroBanner);

        Task UpdateHeroBannerAsync(HeroBanner heroBanner);

        Task DeleteHeroBannerAsync(int heroBannerId);
    }
}
