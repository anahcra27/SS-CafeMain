
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AboutController : ControllerBase
    {
        private readonly AboutService _aboutService;
        private readonly IFileStorageService _fileStorageService;

        public AboutController(
            AboutService aboutService,
            IFileStorageService fileStorageService)
        {
            _aboutService = aboutService;
            _fileStorageService = fileStorageService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAbouts()
        {
            var abouts = await _aboutService.GetAllAboutsAsync();
            return Ok(abouts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAboutById(int id)
        {
            var about = await _aboutService.GetAboutByIdAsync(id);

            if (about == null)
            {
                return NotFound(new
                {
                    message = "About not found."
                });
            }

            return Ok(about);
        }

        [HttpPost]
        public async Task<IActionResult> AddAbout(
            [FromForm] AboutDto aboutDto)
        {
            string? imagePath = null;

            if (aboutDto.Image != null)
            {
                imagePath = await _fileStorageService.UploadFileAsync(
                    aboutDto.Image,
                    "about");
            }

            aboutDto.ImagePath = imagePath;

            try
            {
                await _aboutService.AddAboutAsync(aboutDto);

                return Ok(new
                {
                    message = "About added successfully.",
                    imagePath = imagePath
                });
            }
            catch
            {
                if (!string.IsNullOrWhiteSpace(imagePath))
                {
                    await _fileStorageService.DeleteFileAsync(imagePath);
                }

                throw;
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAbout(
            [FromForm] AboutDto aboutDto)
        {
            var existingAbout =
                await _aboutService.GetAboutByIdAsync(aboutDto.Id);

            if (existingAbout == null)
            {
                return NotFound(new
                {
                    message = "About not found."
                });
            }

            string? oldImagePath = existingAbout.ImagePath;
            string? newImagePath = null;

            if (aboutDto.Image != null)
            {
                newImagePath = await _fileStorageService.UploadFileAsync(
                    aboutDto.Image,
                    "about");

                aboutDto.ImagePath = newImagePath;
            }
            else
            {
                aboutDto.ImagePath = oldImagePath;
            }

            try
            {
                await _aboutService.UpdateAboutAsync(aboutDto);

                if (!string.IsNullOrWhiteSpace(newImagePath) &&
                    !string.IsNullOrWhiteSpace(oldImagePath))
                {
                    await _fileStorageService.DeleteFileAsync(oldImagePath);
                }

                return Ok(new
                {
                    message = "About updated successfully.",
                    imagePath = aboutDto.ImagePath
                });
            }
            catch
            {
                if (!string.IsNullOrWhiteSpace(newImagePath))
                {
                    await _fileStorageService.DeleteFileAsync(newImagePath);
                }

                throw;
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAbout(int id)
        {
            var existingAbout = await _aboutService.GetAboutByIdAsync(id);

            if (existingAbout == null)
            {
                return NotFound(new
                {
                    message = "About not found."
                });
            }

            await _aboutService.DeleteAboutAsync(id);

            if (!string.IsNullOrWhiteSpace(existingAbout.ImagePath))
            {
                await _fileStorageService.DeleteFileAsync(
                    existingAbout.ImagePath);
            }

            return Ok(new
            {
                message = "About deleted successfully."
            });
        }
    }
}