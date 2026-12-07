using Movie.Core.DTO;
using Movie.Core.Pagination;

namespace Movie.Service.Contracts;

public interface IReviewService
{
    Task<PagedResult<ReviewDto>?> GetReviews(int pageSize, int page);
    Task<PagedResult<ReviewDto>?> GetReviewsForMovie(int movieId, int pageSize, int page);
    Task<ReviewDto?> PostReview(int movieId, ReviewCreateDto incomingReview);
    Task<bool> PutReview(int? reviewId, ReviewUpdateDto reviewDto);
    Task<bool> DeleteReview(int? reviewId);
}
