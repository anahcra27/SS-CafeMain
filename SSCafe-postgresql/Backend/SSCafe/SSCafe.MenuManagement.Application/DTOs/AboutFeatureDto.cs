
using Microsoft.AspNetCore.Http;

namespace SSCafe.MenuManagement.Application.DTOs
{
    public class AboutFeatureDto
    {
        public int Id { get; set; }
        public int AboutId { get; set; }

        public IFormFile? Image { get; set; }

        public string? ImagePath { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
