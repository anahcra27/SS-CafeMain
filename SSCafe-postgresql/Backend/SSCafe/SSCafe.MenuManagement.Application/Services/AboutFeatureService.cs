
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class AboutFeatureService
    {
        private readonly IAboutFeature _aboutFeature;

        public AboutFeatureService(IAboutFeature aboutFeature)
        {
            _aboutFeature = aboutFeature;
        }

        public async Task<List<AboutFeatureDto>> GetAllAboutFeaturesAsync()
        {
            var features = await _aboutFeature.GetAllAboutFeaturesAsync();

            return features.Select(aboutFeature => new AboutFeatureDto
            {
                Id = aboutFeature.Id,
                AboutId = aboutFeature.AboutId,
                ImagePath = aboutFeature.ImagePath,
                Title = aboutFeature.Title,
                Description = aboutFeature.Description
            }).ToList();
        }

        public async Task<AboutFeatureDto?> GetAboutFeatureByIdAsync(int aboutFeatureId)
        {
            var aboutFeature =
                await _aboutFeature.GetAboutFeatureByIdAsync(aboutFeatureId);

            if (aboutFeature == null)
                return null;

            return new AboutFeatureDto
            {
                Id = aboutFeature.Id,
                AboutId = aboutFeature.AboutId,
                ImagePath = aboutFeature.ImagePath,
                Title = aboutFeature.Title,
                Description = aboutFeature.Description
            };
        }

        public async Task AddAboutFeatureAsync(AboutFeatureDto aboutFeatureDto)
        {
            var aboutFeature = new AboutFeature
            {
                AboutId = aboutFeatureDto.AboutId,
                ImagePath = aboutFeatureDto.ImagePath,
                Title = aboutFeatureDto.Title,
                Description = aboutFeatureDto.Description
            };

            await _aboutFeature.AddAboutFeatureAsync(aboutFeature);
        }

        public async Task UpdateAboutFeatureAsync(int id, AboutFeatureDto aboutFeatureDto)
        {
            var aboutFeature = await _aboutFeature.GetAboutFeatureByIdAsync(id);

            if (aboutFeature == null)
                throw new KeyNotFoundException("About Feature not found");

            aboutFeature.AboutId = aboutFeatureDto.AboutId;
            aboutFeature.Title = aboutFeatureDto.Title;
            aboutFeature.Description = aboutFeatureDto.Description;

            if (!string.IsNullOrWhiteSpace(aboutFeatureDto.ImagePath))
            {
                aboutFeature.ImagePath = aboutFeatureDto.ImagePath;
            }

            await _aboutFeature.UpdateAboutFeatureAsync(aboutFeature);
        }

        public async Task DeleteAboutFeatureAsync(int id)
        {
            var aboutFeature = await _aboutFeature.GetAboutFeatureByIdAsync(id);

            if (aboutFeature == null)
                throw new KeyNotFoundException("About Feature not found");

            await _aboutFeature.DeleteAboutFeatureAsync(id);
        }
    }
}
