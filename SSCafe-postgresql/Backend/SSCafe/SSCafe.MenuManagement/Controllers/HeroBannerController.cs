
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

        [HttpGet]
        public async Task<IActionResult> GetAllHeroBanners()
        {
            var banners = await _heroBannerService.GetAllHeroBannersAsync();
            return Ok(banners);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetHeroBannerById(int id)
        {
            var banner = await _heroBannerService.GetHeroBannerByIdAsync(id);

            if (banner == null)
                return NotFound(new { message = "Hero Banner not found." });

            return Ok(banner);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddHeroBanner(
            [FromForm] HeroBannerDto heroBannerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _heroBannerService.AddHeroBannerAsync(heroBannerDto);

            return Ok(new
            {
                message = "Hero Banner added successfully."
            });
        }

        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateHeroBanner(
            int id,
            [FromForm] HeroBannerDto heroBannerDto)
        {
            var existingBanner =
                await _heroBannerService.GetHeroBannerByIdAsync(id);

            if (existingBanner == null)
                return NotFound(new { message = "Hero Banner not found." });

            await _heroBannerService.UpdateHeroBannerAsync(id, heroBannerDto);

            return Ok(new
            {
                message = "Hero Banner updated successfully."
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHeroBanner(int id)
        {
            var existingBanner =
                await _heroBannerService.GetHeroBannerByIdAsync(id);

            if (existingBanner == null)
                return NotFound(new { message = "Hero Banner not found." });

            await _heroBannerService.DeleteHeroBannerAsync(id);

            return Ok(new
            {
                message = "Hero Banner deleted successfully."
            });
        }
    }
}
