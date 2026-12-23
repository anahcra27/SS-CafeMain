
using Microsoft.AspNetCore.Http;

namespace SSCafe.MenuManagement.Application.DTOs
{
    public class ReviewDto
    {
        public int Id { get; set; }

        public string UserName { get; set; }

        // Existing S3 image URL
        public string? UserImagePath { get; set; }

        // New image upload
        public IFormFile? UserImage { get; set; }

        public string Comment { get; set; }

        public int Rating { get; set; }
    }
}
