using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class AboutService
    {
        private readonly IAbout _about;
        public AboutService(IAbout about)
        {
            _about = about;
        }
        public IEnumerable<AboutDto> GetAllAbouts()
        {
            return _about.GetAllAbouts().Select(about => new AboutDto
            {
                Id = about.Id,
                Description = about.Description,
                Title = about.Title,
                ImagePath = about.ImagePath
            }).ToList();
        }
        public AboutDto GetAboutById(int aboutId)
        {
            var about = _about.GetAboutById(aboutId);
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
        public void AddAbout(AboutDto aboutDto)
        {
            var about = new About
            {
                ImagePath = aboutDto.ImagePath,
                Title = aboutDto.Title,
                Description = aboutDto.Description
            };
            _about.AddAbout(about);
        }
        public void UpdateAbout(int id, AboutDto aboutDto)
        {
            var about = _about.GetAboutById(id);
            if (about == null)
            {
                throw new Exception("About not found");
            }
            about.ImagePath = aboutDto.ImagePath;
            about.Title = aboutDto.Title;
            about.Description = aboutDto.Description;
            _about.UpdateAbout(about);
        }
        public void DeleteAbout(int aboutId)
        {
            var about = _about.GetAboutById(aboutId);
            if (about == null)
            {
                throw new Exception("About not found");
            }
            _about.DeleteAbout(aboutId);
        }
    }
}