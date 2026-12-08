using Movie.Service.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTO;
using Movie.Core.Pagination;

namespace Movie.Services;

internal class ReviewService : IReviewService
{
    private readonly IUnitOfWork _unitOfWork;
    public ReviewService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<ReviewDto>?> GetReviews(int pageSize, int page)
    {
        var pagedData = await _unitOfWork.Reviews.GetReviews(Math.Clamp(pageSize, 1, 100), page);
        if (pagedData is null || pagedData.Data is null)
            return null;

        var pagedResult = new PagedResult<ReviewDto>
        {
            Meta = pagedData.Meta,
            Data = pagedData.Data.Select(r => new ReviewDto
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating,
                MovieId = r.MovieId
            })           
        };

        return pagedResult;
    }

    public async Task<PagedResult<ReviewDto>?> GetReviewsForMovie(int movieId, int pageSize, int page)
    {
        var pagedData = await _unitOfWork.Reviews.GetReviewsForMovie(movieId, Math.Clamp(pageSize, 1, 100), page);

        if (pagedData is null)
            return null;

        var pagedResult = new PagedResult<ReviewDto>
        {
            Meta = pagedData.Meta,
            Data = pagedData.Data.Select(r => new ReviewDto
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating,
                MovieId = r.MovieId
            })
        };

        return pagedResult;
    }

    public async Task<ReviewDto?> PostReview(int movieId, ReviewCreateDto incomingReview)
    {
        var movie = await _unitOfWork.Movies.AnyAsync(movieId);
        if (!movie)
            return null;

        var review = await _unitOfWork.Reviews.PostReview(movieId, incomingReview);
        
        if (review is null)
            return null;

        await _unitOfWork.CompleteAsync();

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
        if (result) await _unitOfWork.CompleteAsync();
        return result;
    }

    public async Task<bool> DeleteReview(int? reviewId)
    {
        var result = await _unitOfWork.Reviews.DeleteReview(reviewId);
        if (result) await _unitOfWork.CompleteAsync();
        return result;
    }
}
