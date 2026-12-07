using Microsoft.EntityFrameworkCore;
using Movie.Core.DTO;
using Movie.Core.DomainContracts;
using Movie.Core.Model;
using Movie.Data.Context;
using Movie.Core.Pagination;

namespace Movie.Data.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly MovieAPIContext _context;
    public ReviewRepository(MovieAPIContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Review>?> GetReviews(int pageSize, int page)
    {
        var reviewQuery = _context.Reviews.AsQueryable();

        var totalCount = await reviewQuery.CountAsync();

        var reviews = await reviewQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        if (reviews is null)
            return null;

        var pagedResult = new PagedResult<Review>
        {
            Data = reviews,
            Meta = new MetaData
            {
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int) Math.Ceiling((double) totalCount / pageSize)
            }
        };

        return pagedResult;
    }

    public async Task<PagedResult<Review>?> GetReviewsForMovie(int movieId, int pageSize, int page)
    {
        var reviewQuery = _context.Reviews
            .Where(r => r.MovieId == movieId)
            .AsQueryable();

        int totalCount = await reviewQuery.CountAsync();

        var reviews = await reviewQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        if (reviews is null)
            return null;

        var pagedResult = new PagedResult<Review>
        {
            Data = reviews,
            Meta = new MetaData
            {
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            }
        };

        return pagedResult;
    }

    public async Task<Review?> PostReview(int movieId, ReviewCreateDto incomingReview)
    {
        var movie = await _context.Movies.FindAsync(movieId);

        if (movie is null)
            return null;

        var reviewToCreate = new Review
        {
            ReviewerName = incomingReview.ReviewerName,
            Comment = incomingReview.Comment,
            Rating = incomingReview.Rating,
            MovieId = movieId
        };

        _context.Reviews.Add(reviewToCreate);
        //await _context.SaveChangesAsync();

        return reviewToCreate;
    }

    public async Task<bool> PutReview(int? reviewId, ReviewUpdateDto reviewDto)
    {
        if (reviewId != reviewDto.Id)
            return false;

        var review = await _context.Reviews.FindAsync(reviewId);
        if (review is null)
            return false;

        bool isUpdated = (reviewDto.ReviewerName != null && reviewDto.ReviewerName != review.ReviewerName)
            || (reviewDto.Comment != null && reviewDto.Comment != review.Comment)
            || (reviewDto.Rating != null && reviewDto.Rating != review.Rating);
        if (!isUpdated)
            return true;

        review.ReviewerName = reviewDto.ReviewerName ?? review.ReviewerName;
        review.Comment = reviewDto.Comment ?? review.Comment;
        review.Rating = reviewDto.Rating ?? review.Rating;

        _context.Entry(review).State = EntityState.Modified;

        //try
        //{
        //    await _context.SaveChangesAsync();
        //}
        //catch (DbUpdateConcurrencyException)
        //{
        //    if (!ReviewExists(reviewId))
        //    {
        //        return false;
        //    }
        //    else
        //    {
        //        throw;
        //    }
        //}

        return true;
    }

    public async Task<bool> DeleteReview(int? reviewId)
    {
        var review = await _context.Reviews.FindAsync(reviewId);
        if (review is null)
            return false;

        _context.Reviews.Remove(review);
        //await _context.SaveChangesAsync();

        return true;
    }

    private bool ReviewExists(int? id)
    {
        return _context.Reviews.Any(e => e.Id == id);
    }
}
