
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class HeroBannerService
    {
        private readonly IHeroBanner _heroBanner;
        private readonly IFileStorageService _fileStorageService;

        public HeroBannerService(
            IHeroBanner heroBanner,
            IFileStorageService fileStorageService)
        {
            _heroBanner = heroBanner;
            _fileStorageService = fileStorageService;
        }

        public async Task<List<HeroBannerDto>> GetAllHeroBannersAsync()
        {
            var banners = await _heroBanner.GetAllHeroBannersAsync();

            return banners.Select(heroBanner => new HeroBannerDto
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

        public async Task<HeroBannerDto?> GetHeroBannerByIdAsync(int heroBannerId)
        {
            var heroBanner =
                await _heroBanner.GetHeroBannerByIdAsync(heroBannerId);

            if (heroBanner == null)
                return null;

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

        public async Task AddHeroBannerAsync(HeroBannerDto dto)
        {
            var heroBanner = new HeroBanner
            {
                Title = dto.Title,
                Description = dto.Description,
                BgImagePath = await UploadIfProvided(dto.BgImage),
                ImagePath1 = await UploadIfProvided(dto.Image1),
                ImagePath2 = await UploadIfProvided(dto.Image2),
                ImagePath3 = await UploadIfProvided(dto.Image3)
            };

            await _heroBanner.AddHeroBannerAsync(heroBanner);
        }

        public async Task UpdateHeroBannerAsync(int id, HeroBannerDto dto)
        {
            var heroBanner =
                await _heroBanner.GetHeroBannerByIdAsync(id);

            if (heroBanner == null)
                throw new KeyNotFoundException("Hero Banner not found");

            heroBanner.Title = dto.Title;
            heroBanner.Description = dto.Description;

            heroBanner.BgImagePath = await ReplaceImage(
                dto.BgImage, heroBanner.BgImagePath);

            heroBanner.ImagePath1 = await ReplaceImage(
                dto.Image1, heroBanner.ImagePath1);

            heroBanner.ImagePath2 = await ReplaceImage(
                dto.Image2, heroBanner.ImagePath2);

            heroBanner.ImagePath3 = await ReplaceImage(
                dto.Image3, heroBanner.ImagePath3);

            await _heroBanner.UpdateHeroBannerAsync(heroBanner);
        }

        public async Task DeleteHeroBannerAsync(int id)
        {
            var heroBanner =
                await _heroBanner.GetHeroBannerByIdAsync(id);

            if (heroBanner == null)
                throw new KeyNotFoundException("Hero Banner not found");

            await _heroBanner.DeleteHeroBannerAsync(id);

            await DeleteIfProvided(heroBanner.BgImagePath);
            await DeleteIfProvided(heroBanner.ImagePath1);
            await DeleteIfProvided(heroBanner.ImagePath2);
            await DeleteIfProvided(heroBanner.ImagePath3);
        }

        private async Task<string> UploadIfProvided(
            Microsoft.AspNetCore.Http.IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            return await _fileStorageService.UploadFileAsync(
                file, "herobanner");
        }

        private async Task<string> ReplaceImage(
            Microsoft.AspNetCore.Http.IFormFile newFile,
            string existingPath)
        {
            if (newFile == null || newFile.Length == 0)
                return existingPath;

            var newPath = await UploadIfProvided(newFile);

            await DeleteIfProvided(existingPath);

            return newPath;
        }

        private async Task DeleteIfProvided(string filePath)
        {
            if (!string.IsNullOrWhiteSpace(filePath))
                await _fileStorageService.DeleteFileAsync(filePath);
        }
    }
}
