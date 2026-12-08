using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DTO;
using Movie.Core.DomainContracts;
using Movie.Service.Contracts;
using Movie.Core.Pagination;

namespace MovieAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly IServiceManager _serviceManager;
    public ReviewsController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }

    // GET: api/reviews
    // Get all reviews
    [HttpGet]
    public async Task<ActionResult<PagedResult<ReviewDto>?>> GetReviews(int pageSize = 10, int page = 1)
    {
        var result = await _serviceManager.ReviewService.GetReviews(pageSize, page);
        return Ok(result);
    }

    // GET: api/reviews/5
    // Get all reviews for a specific movie
    [HttpGet("{movieId}")]
    public async Task<ActionResult<IEnumerable<ReviewDto>?>> GetReviewsForMovie(int movieId, int pageSize = 10, int page = 1)
    {
        var result = await _serviceManager.ReviewService.GetReviewsForMovie(movieId, pageSize, page);
        if (result is null)
            return NotFound("Could not find reviews for the specified movie.");
        return Ok(result);
    }

    // POST: api/reviews
    // Post a new review for a specific movie
    [HttpPost("{movieId}")]
    public async Task<ActionResult<ReviewCreateDto>> PostReview(int movieId, ReviewCreateDto incomingReview)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var result = await _serviceManager.ReviewService.PostReview(movieId, incomingReview);
        if (result is null)
            return BadRequest("Review could not be created.");
        return CreatedAtAction("PostReview", incomingReview);
    }

    // PUT: api/reviews/5
    // Update a specific review by id
    [HttpPut("{reviewId}")]
    public async Task<IActionResult> PutReview(int? reviewId, ReviewUpdateDto reviewDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var result = await _serviceManager.ReviewService.PutReview(reviewId, reviewDto);
        if (!result)
            return NotFound("Could not update review.");
        return NoContent();
    }

    // DELETE: api/reviews/5
    // Delete a specific review by id
    [HttpDelete("{reviewId}")]
    public async Task<IActionResult> DeleteReview(int? reviewId)
    {
        var result = await _serviceManager.ReviewService.DeleteReview(reviewId);
        if (!result)
            return NotFound("Could not delete review.");
        return NoContent();
    }
}
