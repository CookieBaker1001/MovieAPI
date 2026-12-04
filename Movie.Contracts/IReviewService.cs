using Movie.Core.DTO;

namespace Movie.Contracts;

public interface IReviewService
{
    Task<IEnumerable<ReviewDto>> GetReviews();
    Task<IEnumerable<ReviewDto?>> GetReviewsForMovie(int movieId);
    Task<ReviewCreateDto?> PostReview(int movieId, ReviewCreateDto incomingReview);
    Task<bool> PutReview(int? reviewId, ReviewUpdateDto reviewDto);
    Task<bool> DeleteReview(int? reviewId);
}
