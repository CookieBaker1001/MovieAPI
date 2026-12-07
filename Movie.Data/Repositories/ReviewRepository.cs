using Microsoft.EntityFrameworkCore;
using Movie.Core.DTO;
using Movie.Core.DomainContracts;
using Movie.Core.Model;
using Movie.Data.Context;

namespace Movie.Data.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly MovieAPIContext _context;
    public ReviewRepository(MovieAPIContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Review>> GetReviews()
    {
        var reviews = await _context.Reviews.ToListAsync();
        return reviews;
        //var reviews = await _context.Reviews.Select(r => new ReviewDto
        //{
        //    Id = r.Id,
        //    ReviewerName = r.ReviewerName,
        //    Comment = r.Comment,
        //    Rating = r.Rating,
        //    MovieId = r.MovieId
        //}).ToListAsync();
        //return reviews;
    }

    public async Task<IEnumerable<Review?>> GetReviewsForMovie(int movieId)
    {
        var reviews = await _context.Reviews
            .Where(r => r.MovieId == movieId)
            .ToListAsync();

        if (reviews is null)
            return null;

        return reviews;

        //List<ReviewDto> reviewsToReturn = new List<ReviewDto>();
        //foreach (var review in reviews)
        //{
        //    reviewsToReturn.Add(new ReviewDto
        //    {
        //        Id = review.Id,
        //        ReviewerName = review.ReviewerName,
        //        Comment = review.Comment,
        //        Rating = review.Rating,
        //        MovieId = review.MovieId
        //    });
        //}

        //return reviewsToReturn;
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
        await _context.SaveChangesAsync();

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

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ReviewExists(reviewId))
            {
                return false;
            }
            else
            {
                throw;
            }
        }

        return true;
    }

    public async Task<bool> DeleteReview(int? reviewId)
    {
        var review = await _context.Reviews.FindAsync(reviewId);
        if (review is null)
            return false;

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();

        return true;
    }

    private bool ReviewExists(int? id)
    {
        return _context.Reviews.Any(e => e.Id == id);
    }
}
