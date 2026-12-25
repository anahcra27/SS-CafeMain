
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;
using SSCafe.MenuManagement.Application.Interfaces;

namespace SSCafe.MenuManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AboutFeatureController : ControllerBase
    {
        private readonly AboutFeatureService _aboutFeatureService;
        private readonly IFileStorageService _fileStorageService;

        public AboutFeatureController(
            AboutFeatureService aboutFeatureService,
            IFileStorageService fileStorageService)
        {
            _aboutFeatureService = aboutFeatureService;
            _fileStorageService = fileStorageService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAboutFeatures()
        {
            var features =
                await _aboutFeatureService.GetAllAboutFeaturesAsync();

            return Ok(features);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAboutFeatureById(int id)
        {
            var feature =
                await _aboutFeatureService.GetAboutFeatureByIdAsync(id);

            if (feature == null)
                return NotFound(new { message = "About Feature not found." });

            return Ok(feature);
        }

        [HttpPost]
        public async Task<IActionResult> AddAboutFeature(
            [FromForm] AboutFeatureDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.Image == null || dto.Image.Length == 0)
                return BadRequest("Please select an image.");

            string imagePath = await _fileStorageService.UploadFileAsync(
                dto.Image, "about-features");

            dto.ImagePath = imagePath;

            try
            {
                await _aboutFeatureService.AddAboutFeatureAsync(dto);

                return Ok(new
                {
                    message = "About Feature added successfully.",
                    imagePath
                });
            }
            catch
            {
                await _fileStorageService.DeleteFileAsync(imagePath);
                throw;
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAboutFeature(
            int id,
            [FromForm] AboutFeatureDto dto)
        {
            var existing =
                await _aboutFeatureService.GetAboutFeatureByIdAsync(id);

            if (existing == null)
                return NotFound(new { message = "About Feature not found." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string? newImagePath = null;

            if (dto.Image != null && dto.Image.Length > 0)
            {
                newImagePath = await _fileStorageService.UploadFileAsync(
                    dto.Image, "about-features");

                dto.ImagePath = newImagePath;
            }
            else
            {
                dto.ImagePath = existing.ImagePath;
            }

            try
            {
                await _aboutFeatureService.UpdateAboutFeatureAsync(id, dto);

                if (!string.IsNullOrWhiteSpace(newImagePath) &&
                    !string.IsNullOrWhiteSpace(existing.ImagePath))
                {
                    await _fileStorageService.DeleteFileAsync(existing.ImagePath);
                }

                return Ok(new
                {
                    message = "About Feature updated successfully.",
                    imagePath = dto.ImagePath
                });
            }
            catch
            {
                if (!string.IsNullOrWhiteSpace(newImagePath))
                    await _fileStorageService.DeleteFileAsync(newImagePath);

                throw;
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAboutFeature(int id)
        {
            var existing =
                await _aboutFeatureService.GetAboutFeatureByIdAsync(id);

            if (existing == null)
                return NotFound(new { message = "About Feature not found." });

            await _aboutFeatureService.DeleteAboutFeatureAsync(id);

            if (!string.IsNullOrWhiteSpace(existing.ImagePath))
                await _fileStorageService.DeleteFileAsync(existing.ImagePath);

            return Ok(new { message = "About Feature deleted successfully." });
        }
    }
}
