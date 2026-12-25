
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Interfaces
{
    public interface IAbout
    {
        Task<List<About>> GetAllAboutsAsync();

        Task<About?> GetAboutByIdAsync(int aboutId);

        Task AddAboutAsync(About about);

        Task UpdateAboutAsync(About about);

        Task DeleteAboutAsync(int aboutId);
    }
}