
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AboutController : ControllerBase
    {
        private readonly AboutService _aboutService;

        public AboutController(AboutService aboutService)
        {
            _aboutService = aboutService;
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
        public IActionResult AddAbout([FromForm] AboutDto aboutDto)
        {
            if (aboutDto == null)
                return BadRequest("About details are required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _aboutService.AddAbout(aboutDto);

            return Ok(new
            {
                message = "About added successfully."
            });
        }

        // PUT: api/About/1
        [HttpPut("{id}")]
        public IActionResult UpdateAbout(int id, [FromForm] AboutDto aboutDto)
        {
            if (aboutDto == null)
                return BadRequest("About details are required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingAbout = _aboutService.GetAboutById(id);

            if (existingAbout == null)
                return NotFound(new { message = "About not found." });

            // Keep the existing image path if no new path is provided
            if (string.IsNullOrEmpty(aboutDto.ImagePath))
            {
                aboutDto.ImagePath = existingAbout.ImagePath;
            }

            _aboutService.UpdateAbout(id, aboutDto);

            return Ok(new
            {
                message = "About updated successfully."
            });
        }

        // DELETE: api/About/1
        [HttpDelete("{id}")]
        public IActionResult DeleteAbout(int id)
        {
            var existingAbout = _aboutService.GetAboutById(id);

            if (existingAbout == null)
                return NotFound(new { message = "About not found." });

            _aboutService.DeleteAbout(id);

            return Ok(new
            {
                message = "About deleted successfully."
            });
        }
    }
}
