
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly ReviewService _reviewService;

        public ReviewController(ReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        // GET: api/Review
        [HttpGet]
        public IActionResult GetAllReviews()
        {
            return Ok(_reviewService.GetAllReviews());
        }

        // GET: api/Review/1
        [HttpGet("{id}")]
        public IActionResult GetReviewById(int id)
        {
            var review = _reviewService.GetReviewById(id);

            if (review == null)
                return NotFound(new { message = "Review not found." });

            return Ok(review);
        }

        // POST: api/Review
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddReview(
            [FromForm] ReviewDto reviewDto)
        {
            if (reviewDto == null)
                return BadRequest("Review details are required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _reviewService.AddReview(reviewDto);

            return Ok(new
            {
                message = "Review added successfully."
            });
        }

        // PUT: api/Review/1
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateReview(
            int id,
            [FromForm] ReviewDto reviewDto)
        {
            var existingReview = _reviewService.GetReviewById(id);

            if (existingReview == null)
                return NotFound(new { message = "Review not found." });

            await _reviewService.UpdateReview(id, reviewDto);

            return Ok(new
            {
                message = "Review updated successfully."
            });
        }

        // DELETE: api/Review/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            try
            {
                await _reviewService.DeleteReview(id);

                return Ok(new
                {
                    message = "Review deleted successfully."
                });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
