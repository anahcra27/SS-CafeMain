
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class ReviewService
    {
        private readonly IReview _review;
        private readonly IFileStorageService _fileStorageService;

        public ReviewService(
            IReview review,
            IFileStorageService fileStorageService)
        {
            _review = review;
            _fileStorageService = fileStorageService;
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
                return null;

            return new ReviewDto
            {
                Id = review.Id,
                UserName = review.UserName,
                UserImagePath = review.UserImagePath,
                Comment = review.Comment,
                Rating = review.Rating
            };
        }

        public async Task AddReview(ReviewDto dto)
        {
            string imagePath = null;

            if (dto.UserImage != null && dto.UserImage.Length > 0)
            {
                imagePath = await _fileStorageService.UploadFileAsync(
                    dto.UserImage, "reviews");
            }

            var review = new Review
            {
                UserName = dto.UserName,
                UserImagePath = imagePath,
                Comment = dto.Comment,
                Rating = dto.Rating
            };

            _review.AddReview(review);
        }

        public async Task UpdateReview(int id, ReviewDto dto)
        {
            var review = _review.GetReviewById(id);

            if (review == null)
                throw new Exception("Review not found");

            review.UserName = dto.UserName;
            review.Comment = dto.Comment;
            review.Rating = dto.Rating;

            if (dto.UserImage != null && dto.UserImage.Length > 0)
            {
                string oldImagePath = review.UserImagePath;

                string newImagePath =
                    await _fileStorageService.UploadFileAsync(
                        dto.UserImage, "reviews");

                review.UserImagePath = newImagePath;

                // Save database change before deleting old image.
                _review.UpdateReview(review);

                if (!string.IsNullOrWhiteSpace(oldImagePath))
                {
                    await _fileStorageService.DeleteFileAsync(oldImagePath);
                }

                return;
            }

            // No new image: preserve the existing image.
            _review.UpdateReview(review);
        }

        public async Task DeleteReview(int reviewId)
        {
            var review = _review.GetReviewById(reviewId);

            if (review == null)
                throw new Exception("Review not found");

            // Delete database record first.
            _review.DeleteReview(reviewId);

            if (!string.IsNullOrWhiteSpace(review.UserImagePath))
            {
                await _fileStorageService.DeleteFileAsync(
                    review.UserImagePath);
            }
        }
    }
}
