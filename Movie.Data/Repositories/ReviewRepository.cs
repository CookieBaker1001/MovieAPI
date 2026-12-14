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

    public async Task<PagedResult<Review>> GetReviews(int pageSize, int page)
    {
        var reviewQuery = _context.Reviews.AsQueryable();

        var totalCount = await reviewQuery.CountAsync();

        var reviews = await reviewQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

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

    public async Task<PagedResult<Review>> GetReviewsForMovie(int movieId, int pageSize, int page)
    {
        var reviewQuery = _context.Reviews
            .Where(r => r.MovieId == movieId)
            .AsQueryable();

        int totalCount = await reviewQuery.CountAsync();

        var reviews = await reviewQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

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

    public async Task<Review> PostReview(int movieId, Review review)
    {
        _context.Reviews.Add(review);

        return review;
    }

    public async Task<bool> PutReview(int reviewId, Review review)
    {
        var reviewToUpdate = await _context.Reviews.FindAsync(reviewId);

        review.ReviewerName = reviewToUpdate!.ReviewerName;
        review.Comment = reviewToUpdate.Comment;
        review.Rating = reviewToUpdate.Rating;

        _context.Reviews.Update(review);

        return true;
    }

    public async Task<bool> DeleteReview(int reviewId)
    {
        var review = await _context.Reviews.FindAsync(reviewId);

        _context.Reviews.Remove(review!);

        return true;
    }

    public async Task<bool> AnyAsync(int id)
    {
        return await _context.Reviews.AnyAsync(r => r.Id == id);
    }
}
