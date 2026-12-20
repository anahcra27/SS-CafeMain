
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AboutFeatureController : ControllerBase
    {
        private readonly AboutFeatureService _aboutFeatureService;
        public AboutFeatureController(AboutFeatureService aboutFeatureService)
        {
            _aboutFeatureService = aboutFeatureService;
        }
        [HttpGet]
        public IActionResult GetAllAboutFeatures()
        {
            var aboutFeatures = _aboutFeatureService.GetAllAboutFeatures();
            return Ok(aboutFeatures);
        }
        [HttpGet("{id}")]
        public IActionResult GetAboutFeatureById(int id)
        {
            var aboutFeature = _aboutFeatureService.GetAboutFeatureById(id);
            if (aboutFeature == null)
                return NotFound(new { message = "About Feature not found." });
            return Ok(aboutFeature);
        }
        [HttpPost]
        public IActionResult AddAboutFeature([FromBody] AboutFeatureDto aboutFeatureDto)
        {
            if (aboutFeatureDto == null)
                return BadRequest("About Feature details are required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _aboutFeatureService.AddAboutFeature(aboutFeatureDto);

            return Ok(new
            {
                message = "About Feature added successfully."
            });
        }
        [HttpPut("{id}")]
        public IActionResult UpdateAboutFeature(int id, [FromBody] AboutFeatureDto aboutFeatureDto)
        {
            var existingAboutFeature = _aboutFeatureService.GetAboutFeatureById(id);
            if (existingAboutFeature == null)
                return NotFound(new { message = "About Feature not found." });
            _aboutFeatureService.UpdateAboutFeature(id, aboutFeatureDto);
            return Ok(new
            {
                message = "About Feature updated successfully."
            });
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteAboutFeature(int id)
        {
            var existingAboutFeature = _aboutFeatureService.GetAboutFeatureById(id);
            if (existingAboutFeature == null)
                return NotFound(new { message = "About Feature not found." });
            _aboutFeatureService.DeleteAboutFeature(id);
            return Ok(new
            {
                message = "About Feature deleted successfully."
            });
        }
    }
}
