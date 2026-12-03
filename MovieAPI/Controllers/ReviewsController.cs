using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DTO;
using Movie.Core.DomainContracts;

namespace MovieAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly IReviewRepository _reviewRepository;
    public ReviewsController(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    // GET: api/reviews
    // Get all reviews
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviews()
    {
        var result = await _reviewRepository.GetReviews();
        return Ok(result);
    }

    // GET: api/reviews/5
    // Get all reviews for a specific movie
    [HttpGet("{movieId}")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviewsForMovie(int movieId)
    {
        var result = await _reviewRepository.GetReviewsForMovie(movieId);
        if (result is null)
            return NotFound($"Reviews for movie with id {movieId} do not exist.");
        return Ok(result);
    }

    // POST: api/reviews
    // Post a new review for a specific movie
    [HttpPost("{movieId}")]
    public async Task<ActionResult<ReviewCreateDto>> PostReview(int movieId, ReviewCreateDto incomingReview)
    {
        var result = await _reviewRepository.PostReview(movieId, incomingReview);
        return CreatedAtAction("PostReview", incomingReview);
    }

    // PUT: api/reviews/5
    // Update a specific review by id
    [HttpPut("{reviewId}")]
    public async Task<IActionResult> PutReview(int? reviewId, ReviewUpdateDto reviewDto)
    {
        var result = await _reviewRepository.PutReview(reviewId, reviewDto);
        if (!result)
            return NotFound($"Review with id {reviewId} does not exist.");
        return NoContent();
    }

    // DELETE: api/reviews/5
    // Delete a specific review by id
    [HttpDelete("{reviewId}")]
    public async Task<IActionResult> DeleteReview(int? reviewId)
    {
        var result = await _reviewRepository.DeleteReview(reviewId);
        if (!result)
            return NotFound($"Review with id {reviewId} does not exist.");
        return NoContent();
    }
}
