
using Microsoft.AspNetCore.Http;

namespace SSCafe.MenuManagement.Application.DTOs
{
    public class MenuDto
    {
        public int Id { get; set; }

        public string MenuTitle { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        // Existing S3 image URL
        public string? ImagePath { get; set; }

        // New image upload
        public IFormFile? Image { get; set; }
    }
}
