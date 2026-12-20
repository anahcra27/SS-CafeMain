using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Interfaces
{
    public interface IAboutFeature
    {
        IEnumerable<AboutFeature> GetAllAboutFeatures();
        AboutFeature GetAboutFeatureById(int aboutFeatureId);
        void AddAboutFeature(AboutFeature aboutFeature);
        void UpdateAboutFeature(AboutFeature aboutFeature);
        void DeleteAboutFeature(int aboutFeatureId);
    }
}
