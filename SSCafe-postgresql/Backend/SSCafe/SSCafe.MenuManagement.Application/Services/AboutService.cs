
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class AboutService
    {
        private readonly IAbout _aboutRepository;

        public AboutService(IAbout aboutRepository)
        {
            _aboutRepository = aboutRepository;
        }

        public async Task<List<AboutDto>> GetAllAboutsAsync()
        {
            var abouts = await _aboutRepository.GetAllAboutsAsync();

            return abouts.Select(about => new AboutDto
            {
                Id = about.Id,
                ImagePath = about.ImagePath,
                Title = about.Title,
                Description = about.Description
            }).ToList();
        }

        public async Task<AboutDto?> GetAboutByIdAsync(int aboutId)
        {
            var about = await _aboutRepository.GetAboutByIdAsync(aboutId);

            if (about == null)
            {
                return null;
            }

            return new AboutDto
            {
                Id = about.Id,
                ImagePath = about.ImagePath,
                Title = about.Title,
                Description = about.Description
            };
        }

        public async Task AddAboutAsync(AboutDto aboutDto)
        {
            var about = new About
            {
                ImagePath = aboutDto.ImagePath,
                Title = aboutDto.Title,
                Description = aboutDto.Description
            };

            await _aboutRepository.AddAboutAsync(about);
        }

        public async Task UpdateAboutAsync(AboutDto aboutDto)
        {
            var about = new About
            {
                Id = aboutDto.Id,
                ImagePath = aboutDto.ImagePath,
                Title = aboutDto.Title,
                Description = aboutDto.Description
            };

            await _aboutRepository.UpdateAboutAsync(about);
        }

        public async Task DeleteAboutAsync(int aboutId)
        {
            await _aboutRepository.DeleteAboutAsync(aboutId);
        }
    }
}