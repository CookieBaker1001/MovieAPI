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

        var reviewsDto = reviews.Select(r => new ReviewDto
        {
            Id = r.Id,
            ReviewerName = r.ReviewerName,
            Comment = r.Comment,
            Rating = r.Rating,
            MovieId = r.MovieId
        });

        return reviewsDto;
    }

    public async Task<IEnumerable<ReviewDto?>> GetReviewsForMovie(int movieId)
    {
        var reviews = await _unitOfWork.Reviews.GetReviewsForMovie(movieId);

        if (reviews is null)
            return null;

        var reviewsDto = reviews.Select(r => new ReviewDto
        {
            Id = r.Id,
            ReviewerName = r.ReviewerName,
            Comment = r.Comment,
            Rating = r.Rating,
            MovieId = r.MovieId
        });

        return reviewsDto;
    }

    public async Task<ReviewDto?> PostReview(int movieId, ReviewCreateDto incomingReview)
    {
        var review = await _unitOfWork.Reviews.PostReview(movieId, incomingReview);

        var reviewDto = new ReviewDto
        {
            ReviewerName = review.ReviewerName,
            Comment = review.Comment,
            Rating = review.Rating,
            MovieId = review.MovieId
        };

        return reviewDto;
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
