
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

        // POST: api/HeroBanner
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddHeroBanner(
            [FromForm] HeroBannerDto heroBannerDto)
        {
            if (heroBannerDto == null)
                return BadRequest("Hero Banner details are required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _heroBannerService.AddHeroBanner(heroBannerDto);

            return Ok(new
            {
                message = "Hero Banner added successfully."
            });
        }

        // PUT: api/HeroBanner/1
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateHeroBanner(
            int id,
            [FromForm] HeroBannerDto heroBannerDto)
        {
            var existingHeroBanner =
                _heroBannerService.GetHeroBannerById(id);

            if (existingHeroBanner == null)
                return NotFound(new { message = "Hero Banner not found." });

            await _heroBannerService.UpdateHeroBanner(id, heroBannerDto);

            return Ok(new
            {
                message = "Hero Banner updated successfully."
            });
        }

        // DELETE: api/HeroBanner/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHeroBanner(int id)
        {
            var existingHeroBanner =
                _heroBannerService.GetHeroBannerById(id);

            if (existingHeroBanner == null)
                return NotFound(new { message = "Hero Banner not found." });

            await _heroBannerService.DeleteHeroBanner(id);

            return Ok(new
            {
                message = "Hero Banner deleted successfully."
            });
        }
    }
}
