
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
        public IActionResult GetAllAboutFeatures()
        {
            return Ok(_aboutFeatureService.GetAllAboutFeatures());
        }

        [HttpGet("{id}")]
        public IActionResult GetAboutFeatureById(int id)
        {
            var aboutFeature =
                _aboutFeatureService.GetAboutFeatureById(id);

            if (aboutFeature == null)
                return NotFound(new
                {
                    message = "About Feature not found."
                });

            return Ok(aboutFeature);
        }

        [HttpPost]
        public async Task<IActionResult> AddAboutFeature(
            [FromForm] AboutFeatureDto aboutFeatureDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (aboutFeatureDto.Image == null ||
                aboutFeatureDto.Image.Length == 0)
                return BadRequest("Please select an image.");

            aboutFeatureDto.ImagePath =
                await _fileStorageService.UploadFileAsync(
                    aboutFeatureDto.Image,
                    "about-features"
                );

            _aboutFeatureService.AddAboutFeature(aboutFeatureDto);

            return Ok(new
            {
                message = "About Feature added successfully.",
                imagePath = aboutFeatureDto.ImagePath
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAboutFeature(
            int id,
            [FromForm] AboutFeatureDto aboutFeatureDto)
        {
            var existingAboutFeature =
                _aboutFeatureService.GetAboutFeatureById(id);

            if (existingAboutFeature == null)
                return NotFound(new
                {
                    message = "About Feature not found."
                });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (aboutFeatureDto.Image != null &&
                aboutFeatureDto.Image.Length > 0)
            {
                aboutFeatureDto.ImagePath =
                    await _fileStorageService.UploadFileAsync(
                        aboutFeatureDto.Image,
                        "about-features"
                    );

                if (!string.IsNullOrEmpty(existingAboutFeature.ImagePath))
                {
                    await _fileStorageService.DeleteFileAsync(
                        existingAboutFeature.ImagePath
                    );
                }
            }
            else
            {
                aboutFeatureDto.ImagePath =
                    existingAboutFeature.ImagePath;
            }

            _aboutFeatureService.UpdateAboutFeature(
                id,
                aboutFeatureDto
            );

            return Ok(new
            {
                message = "About Feature updated successfully.",
                imagePath = aboutFeatureDto.ImagePath
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAboutFeature(int id)
        {
            var existingAboutFeature =
                _aboutFeatureService.GetAboutFeatureById(id);

            if (existingAboutFeature == null)
                return NotFound(new
                {
                    message = "About Feature not found."
                });

            if (!string.IsNullOrEmpty(existingAboutFeature.ImagePath))
            {
                await _fileStorageService.DeleteFileAsync(
                    existingAboutFeature.ImagePath
                );
            }

            _aboutFeatureService.DeleteAboutFeature(id);

            return Ok(new
            {
                message = "About Feature deleted successfully."
            });
        }
    }
}
