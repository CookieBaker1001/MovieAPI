using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DTO;
using Movie.Core.DomainContracts;
using Movie.Service.Contracts;
using Movie.Core.Pagination;

namespace MovieAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IServiceManager _serviceManager;
    public MoviesController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }

    // GET: api/movies
    // Get all movies
    [HttpGet]
    public async Task<ActionResult<PagedResult<MovieDto>>> GetMovies(
        [FromQuery] string? genre, int? year, string? actor, 
        int pageSize = 10, int page = 1)
    {
        var result = await _serviceManager.MovieService.GetMovies(genre, year, actor, pageSize, page);
        return Ok(result);
    }

    // GET: api/movies/5
    // Get a specific movie by id
    [HttpGet("{movieId}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int movieId, [FromQuery] bool? withActors)
    {
        var result = await _serviceManager.MovieService.GetMovie(movieId, withActors);
        //var result = await _unitOfWork.Movies.GetMovie(movieId, withActors);
        if (result is null)
            return NotFound("Could not find the specified movie.");
        return Ok(result);
    }

    // GET: api/movies/5/details
    // Get details for a specific movie
    [HttpGet("{movieId}/details")]
    public async Task<ActionResult<MovieSummaryDto>> GetMovieDetails(int movieId) 
    {
        //var result = await _unitOfWork.Movies.GetMovieDetails(movieId);
        var result = await _serviceManager.MovieService.GetMovieDetails(movieId);
        if (result is null)
            return NotFound("Could not find details for the specified movie.");
        return Ok(result);
    }

    // POST: api/movies
    // Post a new movie
    [HttpPost]
    public async Task<ActionResult<MovieCreateDto>> PostMovie(MovieCreateDto incommingMovie)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var result = await _serviceManager.MovieService.PostMovie(incommingMovie);
        if (result is null)
            return BadRequest("Failed to create movie.");
        return CreatedAtAction("PostMovie", new { id = result.Id }, result);
    }

    // POST: api/movies/5
    // Post details to a movie
    [HttpPost("{movieId}")]
    public async Task<ActionResult<MovieDetailsCreateDto>> PostMovieDetails(int movieId, MovieDetailsCreateDto details)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var result = await _serviceManager.MovieService.PostMovieDetails(movieId, details);
        if (result is null)
            return BadRequest("Failed to create movie details.");
        return CreatedAtAction("PostMovieDetails", result);
    }

    // PUT: api/movies/5
    // Update a specific movie by id
    [HttpPut("{movieId}")]
    public async Task<IActionResult> PutMovie(int? movieId, MovieUpdateDto movieDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var result = await _serviceManager.MovieService.PutMovie(movieId, movieDto);
        if (!result)
            return NotFound("Could not update movie.");
        return NoContent();
    }

    // DELETE: api/movies/5
    // Delete a specific movie by id
    [HttpDelete("{movieId}")]
    public async Task<IActionResult> DeleteMovie(int? movieId)
    {
        var result = await _serviceManager.MovieService.DeleteMovie(movieId);
        if (!result)
            return NotFound("Could not delete movie.");
        return NoContent();
    }
}
