using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.DTO;
using Movie.Core.Pagination;
using Movie.Service.Contracts;
using System.Text;

namespace MovieAPI.Controllers;

/// <summary>
/// Controller for managing reviews in the MovieAPI. Provides endpoints for retrieving, creating, updating, and deleting reviews, as well as retrieving reviews for specific movies.
/// </summary>
[ApiController]
[Route("api/v{version:ApiVersion}/[controller]")]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
public class ReviewsController : ControllerBase
{
    private readonly IServiceManager _serviceManager;

    /// <summary>
    /// Allows the controller to access the service layer for review-related operations.
    /// </summary>
    /// <param name="serviceManager">An instance of the service manager.</param>
    public ReviewsController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }

    /// <summary>
    /// Gets a list of reviews with optional pagination. Returns a paged result of reviews.
    /// </summary>
    /// <param name="pageSize">The number of reviews to return per page.</param>
    /// <param name="page">The page number to return.</param>
    /// <returns>A list of reviews with added metadata.</returns>
    [HttpGet]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<PagedResult<ReviewDto>?>> GetReviews(int pageSize = 10, int page = 1)
    {
        var result = await _serviceManager.ReviewService.GetReviews(pageSize, page);
        return Ok(result);
    }

    /// <summary>
    /// Gets a list of reviews for a specific movie. Supports pagination with page size and page number parameters.
    /// </summary>
    /// <param name="movieId">The ID of the movie for which to retrieve reviews.</param>
    /// <param name="pageSize">The number of reviews to return per page.</param>
    /// <param name="page">The page number to return.</param>
    /// <returns>A list of reviews with added metadata.</returns>
    [HttpGet("{movieId}")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<PagedResult<ReviewDto>?>> GetReviewsForMovie(int movieId, int pageSize = 10, int page = 1)
    {
        var result = await _serviceManager.ReviewService.GetReviewsForMovie(movieId, pageSize, page);
        if (result is null)
            return NotFound("Could not find reviews for the specified movie.");
        return Ok(result);
    }

    /// <summary>
    /// Creates a new review for a specific movie. Returns the created review with its assigned ID.
    /// </summary>
    /// <param name="movieId">The ID of the movie for which to create a review.</param>
    /// <param name="incomingReview">The data for the new review.</param>
    /// <returns>A review.</returns>
    [HttpPost("{movieId}")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<ReviewCreateDto>> PostReview(int movieId, ReviewCreateDto incomingReview)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var result = await _serviceManager.ReviewService.PostReview(movieId, incomingReview);
        if (result is null)
            return BadRequest("Review could not be created.");
        return CreatedAtAction("PostReview", incomingReview);
    }

    /// <summary>
    /// Adds new information about a specific review to an already existing review. Returns the updated review with its assigned ID.
    /// </summary>
    /// <param name="reviewId">The ID of the review to update.</param>
    /// <param name="reviewDto">The data for the updated review.</param>
    /// <returns>Nothing.</returns>
    [HttpPut("{reviewId}")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult> PutReview(int reviewId, ReviewUpdateDto reviewDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var result = await _serviceManager.ReviewService.PutReview(reviewId, reviewDto);
        if (!result)
            return NotFound("Could not update review.");
        return NoContent();
    }

    /// <summary>
    /// Removes a specific review from the database by id. Returns no content if successful, or not found if the review does not exist.
    /// </summary>
    /// <param name="reviewId">The ID of the review to delete.</param>
    /// <returns>Nothing.</returns>
    [HttpDelete("{reviewId}")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult> DeleteReview(int reviewId)
    {
        var result = await _serviceManager.ReviewService.DeleteReview(reviewId);
        if (!result)
            return NotFound("Could not delete review.");
        return NoContent();
    }

    /// <summary>
    /// Test endpoint for version 2 of the controller
    /// </summary>
    /// <param name="name">Name parameter</param>
    /// <param name="age">Age parameter</param>
    /// <returns>Greeting string</returns>
    [HttpGet]
    [MapToApiVersion("2.0")]
    public async Task<ActionResult> GetRandomInfoV2([FromQuery] string? name, int? age)
    {
        StringBuilder result = new StringBuilder();
        result.AppendLine($"Hello from version 2 of the Reviews Controller!");
        if (name is not null) result.AppendLine($"Your name is {name}");
        if (age is not null) result.AppendLine($"Your age is {age}");
        return Ok(result.ToString());
    }
}
