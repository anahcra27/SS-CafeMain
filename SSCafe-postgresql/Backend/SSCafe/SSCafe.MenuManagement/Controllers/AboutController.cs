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

        public AboutController(AboutService aboutService, IFileStorageService fileStorageService)
        {
            _aboutService = aboutService;
            _fileStorageService = fileStorageService;
        }

        // GET: api/About
        [HttpGet]
        public IActionResult GetAllAbouts()
        {
            var about = _aboutService.GetAllAbouts();
            return Ok(about);
        }

        // GET: api/About/1
        [HttpGet("{id}")]
        public IActionResult GetAboutById(int id)
        {
            var about = _aboutService.GetAboutById(id);

            if (about == null)
                return NotFound(new { message = "About not found." });

            return Ok(about);
        }

        // POST: api/About
        [HttpPost]
        public async Task<IActionResult> AddAbout([FromForm] AboutDto aboutDto)
        {
            if (aboutDto == null)
                return BadRequest("About details are required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (aboutDto.Image != null && aboutDto.Image.Length > 0)
            {
                aboutDto.ImagePath = await _fileStorageService.UploadFileAsync(aboutDto.Image, "about");
            }

            _aboutService.AddAbout(aboutDto);

            return Ok(new
            {
                message = "About added successfully.",
                imagePath = aboutDto.ImagePath
            });
        }

        // PUT: api/About/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAbout(int id, [FromForm] AboutDto aboutDto)
        {
            if (aboutDto == null)
                return BadRequest("About details are required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingAbout = _aboutService.GetAboutById(id);

            if (existingAbout == null)
                return NotFound(new { message = "About not found." });

            if (aboutDto.Image != null && aboutDto.Image.Length > 0)
            {
                // Delete old image from S3 if one existed
                if (!string.IsNullOrEmpty(existingAbout.ImagePath))
                {
                    await _fileStorageService.DeleteFileAsync(existingAbout.ImagePath);
                }

                // Upload the new image to S3
                aboutDto.ImagePath = await _fileStorageService.UploadFileAsync(aboutDto.Image, "about");
            }
            else
            {
                // Keep existing S3 URL if no new file was uploaded
                aboutDto.ImagePath = existingAbout.ImagePath;
            }

            _aboutService.UpdateAbout(id, aboutDto);

            return Ok(new
            {
                message = "About updated successfully.",
                imagePath = aboutDto.ImagePath
            });
        }

        // DELETE: api/About/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAbout(int id)
        {
            var existingAbout = _aboutService.GetAboutById(id);

            if (existingAbout == null)
                return NotFound(new { message = "About not found." });

            // Delete image from S3 before deleting the database record
            if (!string.IsNullOrEmpty(existingAbout.ImagePath))
            {
                await _fileStorageService.DeleteFileAsync(existingAbout.ImagePath);
            }

            _aboutService.DeleteAbout(id);

            return Ok(new
            {
                message = "About deleted successfully."
            });
        }
    }
}