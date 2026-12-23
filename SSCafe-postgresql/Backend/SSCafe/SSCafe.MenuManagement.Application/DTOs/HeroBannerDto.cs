
using Microsoft.AspNetCore.Http;

namespace SSCafe.MenuManagement.Application.DTOs
{
    public class HeroBannerDto
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        // Existing S3 image URLs
        public string? BgImagePath { get; set; }
        public string? ImagePath1 { get; set; }
        public string? ImagePath2 { get; set; }
        public string? ImagePath3 { get; set; }

        // New image uploads
        public IFormFile? BgImage { get; set; }
        public IFormFile? Image1 { get; set; }
        public IFormFile? Image2 { get; set; }
        public IFormFile? Image3 { get; set; }
    }
}
