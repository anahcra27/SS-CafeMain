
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
            var reviews = _reviewService.GetAllReviews();
            return Ok(reviews);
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
        public IActionResult AddReview([FromBody] ReviewDto reviewDto)
        {
            if (reviewDto == null)
                return BadRequest("Review details are required.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            _reviewService.AddReview(reviewDto);
            return Ok(new
            {
                message = "Review added successfully."
            });
        }
        // PUT: api/Review
        [HttpPut("{id}")]
        public IActionResult UpdateReview(int id, [FromBody] ReviewDto reviewDto)
        {
            var existingReview = _reviewService.GetReviewById(id);
            if (existingReview == null)
                return NotFound(new { message = "Review not found." });
            _reviewService.UpdateReview(id, reviewDto);
            return Ok(new
            {
                message = "Review updated successfully."
            });
        }
        // DELETE: api/Review/1
        [HttpDelete("{id}")]
        public IActionResult DeleteReview(int id)
        {
            try
            {
                _reviewService.DeleteReview(id);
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
