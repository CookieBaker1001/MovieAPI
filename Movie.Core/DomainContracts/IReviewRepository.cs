using Movie.Core.DTO;

namespace Movie.Core.DomainContracts;

public interface IReviewRepository
{
    Task<IEnumerable<ReviewDto>> GetReviews();
    Task<IEnumerable<ReviewDto?>> GetReviewsForMovie(int movieId);
    Task<ReviewCreateDto?> PostReview(int movieId, ReviewCreateDto incomingReview);
    Task<bool> PutReview(int? reviewId, ReviewUpdateDto reviewDto);
    Task<bool> DeleteReview(int? reviewId);
}
