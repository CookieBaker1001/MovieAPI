using Movie.Core.DTO;
using Movie.Core.Model;
using Movie.Core.Pagination;

namespace Movie.Core.DomainContracts;

public interface IReviewRepository
{
    Task<PagedResult<Review>> GetReviews(int pageSize, int page);
    Task<PagedResult<Review>> GetReviewsForMovie(int movieId, int pageSize, int pages);
    Task<Review> PostReview(int movieId, Review incomingReview);
    Task<bool> PutReview(int reviewId, Review reviewDto);
    Task<bool> DeleteReview(int reviewId);
    Task<bool> AnyAsync(int id);
}
