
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

        public async Task<List<ReviewDto>> GetAllReviewsAsync()
        {
            var reviews = await _review.GetAllReviewsAsync();

            return reviews.Select(review => new ReviewDto
            {
                Id = review.Id,
                UserName = review.UserName,
                UserImagePath = review.UserImagePath,
                Comment = review.Comment,
                Rating = review.Rating
            }).ToList();
        }

        public async Task<ReviewDto?> GetReviewByIdAsync(int reviewId)
        {
            var review = await _review.GetReviewByIdAsync(reviewId);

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

        public async Task AddReviewAsync(ReviewDto dto)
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

            await _review.AddReviewAsync(review);
        }

        public async Task UpdateReviewAsync(int id, ReviewDto dto)
        {
            var review = await _review.GetReviewByIdAsync(id);

            if (review == null)
                throw new KeyNotFoundException("Review not found");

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

                await _review.UpdateReviewAsync(review);

                if (!string.IsNullOrWhiteSpace(oldImagePath))
                {
                    await _fileStorageService.DeleteFileAsync(oldImagePath);
                }

                return;
            }

            await _review.UpdateReviewAsync(review);
        }

        public async Task DeleteReviewAsync(int reviewId)
        {
            var review = await _review.GetReviewByIdAsync(reviewId);

            if (review == null)
                throw new KeyNotFoundException("Review not found");

            await _review.DeleteReviewAsync(reviewId);

            if (!string.IsNullOrWhiteSpace(review.UserImagePath))
            {
                await _fileStorageService.DeleteFileAsync(
                    review.UserImagePath);
            }
        }
    }
}
