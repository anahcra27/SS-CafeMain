using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class HeroBannerService
    {
        private readonly IHeroBanner _heroBanner;
        public HeroBannerService(IHeroBanner heroBanner)
        {
            _heroBanner = heroBanner;
        }
        public IEnumerable<HeroBannerDto> GetAllHeroBanners()
        {
            return _heroBanner.GetAllHeroBanners().Select(heroBanner => new HeroBannerDto
            {
                Id = heroBanner.Id,
                Title = heroBanner.Title,
                Description = heroBanner.Description,
                BgImagePath = heroBanner.BgImagePath,
                ImagePath1 = heroBanner.ImagePath1,
                ImagePath2 = heroBanner.ImagePath2,
                ImagePath3 = heroBanner.ImagePath3
            }).ToList();
        }
        public HeroBannerDto GetHeroBannerById(int heroBannerId)
        {
            var heroBanner = _heroBanner.GetHeroBannerById(heroBannerId);
            if (heroBanner == null)
            {
                return null;
            }
            return new HeroBannerDto
            {
                Id = heroBanner.Id,
                Title = heroBanner.Title,
                Description = heroBanner.Description,
                BgImagePath = heroBanner.BgImagePath,
                ImagePath1 = heroBanner.ImagePath1,
                ImagePath2 = heroBanner.ImagePath2,
                ImagePath3 = heroBanner.ImagePath3
            };
        }
        public void AddHeroBanner(HeroBannerDto heroBannerDto)
        {
            var heroBanner = new HeroBanner
            {
                Title = heroBannerDto.Title,
                Description = heroBannerDto.Description,
                BgImagePath = heroBannerDto.BgImagePath,
                ImagePath1 = heroBannerDto.ImagePath1,
                ImagePath2 = heroBannerDto.ImagePath2,
                ImagePath3 = heroBannerDto.ImagePath3
            };
            _heroBanner.AddHeroBanner(heroBanner);
        }
        public void UpdateHeroBanner(int id, HeroBannerDto heroBannerDto)
        {
            var heroBanner = _heroBanner.GetHeroBannerById(id);
            if (heroBanner == null)
            {
                throw new Exception("Hero Banner not found");
            }
            heroBanner.Title = heroBannerDto.Title;
            heroBanner.Description = heroBannerDto.Description;
            heroBanner.BgImagePath = heroBannerDto.BgImagePath;
            heroBanner.ImagePath1 = heroBannerDto.ImagePath1;
            heroBanner.ImagePath2 = heroBannerDto.ImagePath2;
            heroBanner.ImagePath3 = heroBannerDto.ImagePath3;
            _heroBanner.UpdateHeroBanner(heroBanner);
        }
        public void DeleteHeroBanner(int id)
        {
            var heroBanner = _heroBanner.GetHeroBannerById(id);
            if (heroBanner == null)
            {
                throw new Exception("Hero Banner not found");
            }
            _heroBanner.DeleteHeroBanner(id);
        }
    }
}

