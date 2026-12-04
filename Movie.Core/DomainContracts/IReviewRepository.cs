using Movie.Core.DTO;
using Movie.Core.Model;

namespace Movie.Core.DomainContracts;

public interface IReviewRepository
{
    Task<IEnumerable<Review>> GetReviews();
    Task<IEnumerable<Review?>> GetReviewsForMovie(int movieId);
    Task<Review?> PostReview(int movieId, ReviewCreateDto incomingReview);
    Task<bool> PutReview(int? reviewId, ReviewUpdateDto reviewDto);
    Task<bool> DeleteReview(int? reviewId);
}
