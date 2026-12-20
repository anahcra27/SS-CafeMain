
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HeroBannerController : ControllerBase
    {
        private readonly HeroBannerService _heroBannerService;
        public HeroBannerController(HeroBannerService heroBannerService)
        {
            _heroBannerService = heroBannerService;
        }
        // GET: api/HeroBanner
        [HttpGet]
        public IActionResult GetAllHeroBanners()
        {
            var heroBanners = _heroBannerService.GetAllHeroBanners();
            return Ok(heroBanners);
        }
        // GET: api/HeroBanner/1
        [HttpGet("{id}")]
        public IActionResult GetHeroBannerById(int id)
        {
            var heroBanner = _heroBannerService.GetHeroBannerById(id);
            if (heroBanner == null)
                return NotFound(new { message = "Hero Banner not found." });
            return Ok(heroBanner);
        }
        [HttpPost]
        public IActionResult AddHeroBanner([FromBody] HeroBannerDto heroBannerDto)
        {
            if (heroBannerDto == null)
                return BadRequest("Hero Banner details are required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _heroBannerService.AddHeroBanner(heroBannerDto);

            return Ok(new
            {
                message = "Hero Banner added successfully."
            });
        }
        [HttpPut("{id}")]
        public IActionResult UpdateHeroBanner(int id, [FromBody] HeroBannerDto heroBannerDto)
        {
            var existingHeroBanner = _heroBannerService.GetHeroBannerById(id);
            if (existingHeroBanner == null)
                return NotFound(new { message = "Hero Banner not found." });

            _heroBannerService.UpdateHeroBanner(id, heroBannerDto);
            return Ok(new
            {
                message = "Hero Banner updated successfully."
            });
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteHeroBanner(int id)
        {
            var existingHeroBanner = _heroBannerService.GetHeroBannerById(id);
            if (existingHeroBanner == null)
                return NotFound(new { message = "Hero Banner not found." });
            _heroBannerService.DeleteHeroBanner(id);
            return Ok(new
            {
                message = "Hero Banner deleted successfully."
            });
        }
    }
}
