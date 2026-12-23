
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

        public IEnumerable<AboutFeatureDto> GetAllAboutFeatures()
        {
            return _aboutFeature.GetAllAboutFeatures()
                .Select(aboutFeature => new AboutFeatureDto
                {
                    Id = aboutFeature.Id,
                    AboutId = aboutFeature.AboutId,
                    ImagePath = aboutFeature.ImagePath,
                    Title = aboutFeature.Title,
                    Description = aboutFeature.Description
                }).ToList();
        }

        public AboutFeatureDto GetAboutFeatureById(int aboutFeatureId)
        {
            var aboutFeature =
                _aboutFeature.GetAboutFeatureById(aboutFeatureId);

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

        public void AddAboutFeature(AboutFeatureDto aboutFeatureDto)
        {
            var aboutFeature = new AboutFeature
            {
                AboutId = aboutFeatureDto.AboutId,
                ImagePath = aboutFeatureDto.ImagePath,
                Title = aboutFeatureDto.Title,
                Description = aboutFeatureDto.Description
            };

            _aboutFeature.AddAboutFeature(aboutFeature);
        }

        public void UpdateAboutFeature(int id, AboutFeatureDto aboutFeatureDto)
        {
            var aboutFeature = _aboutFeature.GetAboutFeatureById(id);

            if (aboutFeature == null)
                throw new Exception("About Feature not found");

            aboutFeature.AboutId = aboutFeatureDto.AboutId;
            aboutFeature.Title = aboutFeatureDto.Title;
            aboutFeature.Description = aboutFeatureDto.Description;

            if (!string.IsNullOrWhiteSpace(aboutFeatureDto.ImagePath))
            {
                aboutFeature.ImagePath = aboutFeatureDto.ImagePath;
            }

            _aboutFeature.UpdateAboutFeature(aboutFeature);
        }

        public void DeleteAboutFeature(int id)
        {
            var aboutFeature = _aboutFeature.GetAboutFeatureById(id);

            if (aboutFeature == null)
                throw new Exception("About Feature not found");

            _aboutFeature.DeleteAboutFeature(id);
        }
    }
}
