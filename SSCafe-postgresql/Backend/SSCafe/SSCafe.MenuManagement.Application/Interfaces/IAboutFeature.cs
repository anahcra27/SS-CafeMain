
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Interfaces
{
    public interface IAboutFeature
    {
        Task<List<AboutFeature>> GetAllAboutFeaturesAsync();

        Task<AboutFeature?> GetAboutFeatureByIdAsync(int aboutFeatureId);

        Task AddAboutFeatureAsync(AboutFeature aboutFeature);

        Task UpdateAboutFeatureAsync(AboutFeature aboutFeature);

        Task DeleteAboutFeatureAsync(int aboutFeatureId);
    }
}
