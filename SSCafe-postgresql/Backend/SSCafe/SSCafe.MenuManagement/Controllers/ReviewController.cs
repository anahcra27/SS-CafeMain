
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly ReviewService _reviewService;

        public ReviewController(ReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllReviews()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();
            return Ok(reviews);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReviewById(int id)
        {
            var review = await _reviewService.GetReviewByIdAsync(id);

            if (review == null)
                return NotFound(new { message = "Review not found." });

            return Ok(review);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddReview(
            [FromForm] ReviewDto reviewDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _reviewService.AddReviewAsync(reviewDto);

            return Ok(new
            {
                message = "Review added successfully."
            });
        }

        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateReview(
            int id,
            [FromForm] ReviewDto reviewDto)
        {
            var existingReview = await _reviewService.GetReviewByIdAsync(id);

            if (existingReview == null)
                return NotFound(new { message = "Review not found." });

            await _reviewService.UpdateReviewAsync(id, reviewDto);

            return Ok(new
            {
                message = "Review updated successfully."
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var existingReview = await _reviewService.GetReviewByIdAsync(id);

            if (existingReview == null)
                return NotFound(new { message = "Review not found." });

            await _reviewService.DeleteReviewAsync(id);

            return Ok(new
            {
                message = "Review deleted successfully."
            });
        }
    }
}
