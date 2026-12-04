using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTO;

namespace Movie.Services;

internal class ReviewService : IReviewService
{
    private readonly IUnitOfWork _unitOfWork;
    public ReviewService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ReviewDto>> GetReviews()
    {
        var reviews = await _unitOfWork.Reviews.GetReviews();
        return reviews;
    }

    public async Task<IEnumerable<ReviewDto?>> GetReviewsForMovie(int movieId)
    {
        var reviews = await _unitOfWork.Reviews.GetReviewsForMovie(movieId);
        return reviews;
    }

    public async Task<ReviewCreateDto?> PostReview(int movieId, ReviewCreateDto incomingReview)
    {
        var review = await _unitOfWork.Reviews.PostReview(movieId, incomingReview);
        return review;
    }

    public async Task<bool> PutReview(int? reviewId, ReviewUpdateDto reviewDto)
    {
        var result = await _unitOfWork.Reviews.PutReview(reviewId, reviewDto);
        return result;
    }

    public async Task<bool> DeleteReview(int? reviewId)
    {
        var result = await _unitOfWork.Reviews.DeleteReview(reviewId);
        return result;
    }
}
