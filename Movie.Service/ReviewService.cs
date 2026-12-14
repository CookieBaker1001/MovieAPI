using Movie.Core.DomainContracts;
using Movie.Core.DTO;
using Movie.Core.Exceptions;
using Movie.Core.Model;
using Movie.Core.Pagination;
using Movie.Service.Contracts;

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

    public async Task<PagedResult<ReviewDto>> GetReviewsForMovie(int movieId, int pageSize, int page)
    {
        if (!await _unitOfWork.Movies.AnyAsync(movieId))
            throw new NotFoundException($"Movie with id {movieId} was not found.");

        var pagedData = await _unitOfWork.Reviews.GetReviewsForMovie(movieId, Math.Clamp(pageSize, 1, 100), page);

        var pagedResult = new PagedResult<ReviewDto>
        {
            Meta = pagedData!.Meta,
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

    public async Task<ReviewDto> PostReview(int movieId, ReviewCreateDto incomingReview)
    {
        if (!await _unitOfWork.Movies.AnyAsync(movieId))
            throw new NotFoundException($"Movie with id {movieId} was not found.");

        var review = new Review
        {
            ReviewerName = incomingReview.ReviewerName,
            Comment = incomingReview.Comment,
            Rating = incomingReview.Rating,
            MovieId = movieId
        };

        var reviewResult = await _unitOfWork.Reviews.PostReview(movieId, review);

        await _unitOfWork.CompleteAsync();

        var reviewDto = new ReviewDto
        {
            ReviewerName = reviewResult.ReviewerName,
            Comment = reviewResult.Comment,
            Rating = reviewResult.Rating,
            MovieId = reviewResult.MovieId
        };

        return reviewDto;
    }

    public async Task<bool> PutReview(int reviewId, ReviewUpdateDto reviewDto)
    {
        if (reviewId != reviewDto.Id)
            throw new BadRequestException($"Review ID of {reviewId} does not match the ID {reviewDto.Id} in the request body.");

        if (!await _unitOfWork.Reviews.AnyAsync(reviewId))
            throw new NotFoundException($"Review with id {reviewId} was not found.");

        var review = new Review
        {
            Id = reviewDto.Id,
            ReviewerName = reviewDto.ReviewerName,
            Comment = reviewDto.Comment,
            Rating = reviewDto.Rating
        };

        await _unitOfWork.Reviews.PutReview(reviewId, review);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> DeleteReview(int reviewId)
    {
        if (!await _unitOfWork.Reviews.AnyAsync(reviewId))
            throw new NotFoundException($"Review with id {reviewId} was not found.");

        await _unitOfWork.Reviews.DeleteReview(reviewId);
        await _unitOfWork.CompleteAsync();
        return true;
    }
}
