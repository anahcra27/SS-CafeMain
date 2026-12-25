
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Interfaces
{
    public interface IReview
    {
        Task<List<Review>> GetAllReviewsAsync();

        Task<Review?> GetReviewByIdAsync(int reviewId);

        Task AddReviewAsync(Review review);

        Task UpdateReviewAsync(Review review);

        Task DeleteReviewAsync(int reviewId);
    }
}
