using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class ReviewService
    {
        private readonly IReview _review;
        public ReviewService(IReview review)
        {
            _review = review;
        }
        public IEnumerable<ReviewDto> GetAllReviews()
        {
            return _review.GetAllReviews().Select(review => new ReviewDto
            {
                Id = review.Id,
                UserName = review.UserName,
                UserImagePath = review.UserImagePath,
                Comment = review.Comment,
                Rating = review.Rating
            }).ToList();
        }
        public ReviewDto GetReviewById(int reviewId)
        {
            var review = _review.GetReviewById(reviewId);
            if (review == null)
            {
                return null;
            }
            return new ReviewDto
            {
                Id = review.Id,
                UserName = review.UserName,
                UserImagePath = review.UserImagePath,
                Comment = review.Comment,
                Rating = review.Rating
            };
        }
        public void AddReview(ReviewDto reviewDto)
        {
            var review = new Review
            {
                UserName = reviewDto.UserName,
                UserImagePath = reviewDto.UserImagePath,
                Comment = reviewDto.Comment,
                Rating = reviewDto.Rating
            };
            _review.AddReview(review);
        }
        public void UpdateReview(int id, ReviewDto reviewDto)
        {
            var review = _review.GetReviewById(id);
            if (review == null)
            {
                throw new Exception("Review not found");
            }
            review.UserName = reviewDto.UserName;
            review.UserImagePath = reviewDto.UserImagePath;
            review.Comment = reviewDto.Comment;
            review.Rating = reviewDto.Rating;
            _review.UpdateReview(review);
        }
        public void DeleteReview(int reviewId)
        {
            var review = _review.GetReviewById(reviewId);
            if (review == null)
            {
                throw new Exception("Review not found");
            }
            _review.DeleteReview(reviewId);
        }
    }
}
