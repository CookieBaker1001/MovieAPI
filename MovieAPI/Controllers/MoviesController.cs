using Microsoft.AspNetCore.Mvc;
using Movie.Core.DTO;
using Movie.Service.Contracts;
using Movie.Core.Pagination;
using Microsoft.AspNetCore.JsonPatch;
using Asp.Versioning;
using System.Text;
using Microsoft.AspNetCore.Authorization;

namespace MovieAPI.Controllers;

/// <summary>
/// Controller for managing movies in the MovieAPI. Provides endpoints for retrieving, creating, updating, and deleting movies, as well as retrieving movie details and associated actors.
/// </summary>
[ApiController]
[Route("api/v{version:ApiVersion}/[controller]")]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Authorize]
public class MoviesController : ControllerBase
{
    private readonly ILogger<MoviesController> _logger;
    private readonly IServiceManager _serviceManager;

    /// <summary>
    /// Allows the controller to access the service layer for movie-related operations.
    /// </summary>
    /// <param name="serviceManager">An instance of the service manager.</param>
    /// <param name="logger">An instance of the logger.</param>
    public MoviesController(IServiceManager serviceManager, ILogger<MoviesController> logger)
    {
        _serviceManager = serviceManager;
        _logger = logger;
    }

    /// <summary>
    /// Gets a list of movies with optional filtering by genre, year, and actor. Supports pagination with page size and page number parameters.
    /// </summary>
    /// <param name="genre">The genre of the movies to filter by. Has to be an int that corresponds with a genre in the database.</param>
    /// <param name="year">The year of the movies to filter by.</param>
    /// <param name="actor">The actor to filter by.</param>
    /// <param name="pageSize">The number of movies to return per page.</param>
    /// <param name="page">The page number to return.</param>
    /// <returns>A list of movies with added metadata.</returns>
    [HttpGet]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<PagedResult<MovieDto>>> GetMovies(
        [FromQuery] string? genre, int? year, string? actor,
        int pageSize = 10, int page = 1)
    {
        _logger.LogInformation("Fetching movies\nParams:\n Genre: {0}, Year: {1}, Actor: {2}, Page Size: {3}, Page: {4}", genre, year, actor, pageSize, page);
        var result = await _serviceManager.MovieService.GetMovies(genre, year, actor, pageSize, page);

        _logger.LogInformation("Successfully fetched movies.");
        return Ok(result);
    }

    /// <summary>
    /// Gets a specific movie by id, with optional inclusion of actors. 
    /// </summary>
    /// <param name="movieId">The ID of the movie to retrieve.</param>
    /// <param name="withActors">Whether to include the actors in the response.</param>
    /// <param name="withDetails">Whether to include the details in the response.</param>
    /// <returns>A movie.</returns>
    [HttpGet("{movieId}")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<MovieDto>> GetMovie(int movieId, [FromQuery] bool? withDetails, bool? withActors)
    {
        _logger.LogInformation("Fetching Movie\nParams:\n MovieId: {0}, With Details?: {1}, With Actors?: {2}", movieId, withDetails, withActors);
        var result = await _serviceManager.MovieService.GetMovie(movieId, withDetails, withActors);
        if (result is null)
        {
            _logger.LogWarning("Movie with ID {0} was not found.", movieId);
            return NotFound("Could not find the specified movie.");
        }
        _logger.LogInformation("Successfully fetched movie with Id {0}.", movieId);
        return Ok(result);
    }

    /// <summary>
    /// Gets the details of a specific movie by id, including its reviews and ratings.
    /// </summary>
    /// <param name="movieId">The ID of the movie for which to retrieve details.</param>
    /// <returns>A movie summary.</returns>
    [HttpGet("{movieId}/details")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<MovieSummaryDto>> GetMovieSummary(int movieId)
    {
        _logger.LogInformation("Fetching Movie Details\nParams:\n MovieId: {0}", movieId);
        var result = await _serviceManager.MovieService.GetMovieSummary(movieId);
        if (result is null)
        {
            _logger.LogWarning("Movie details for movie Id {0} was not found.", movieId);
            return NotFound("Could not find details for the specified movie.");
        }
        _logger.LogInformation("Successfully fetched movie details for movie Id {0}.", movieId);
        return Ok(result);
    }

    /// <summary>
    /// Adds a new movie to the database. Returns the created movie with its assigned ID.
    /// </summary>
    /// <param name="incommingMovie">The data for the new movie.</param>
    /// <returns>A movie.</returns>
    [HttpPost]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<MovieCreateDto>> PostMovie(MovieCreateDto incommingMovie)
    {
        _logger.LogInformation("Creating Movie\nParams:\n MovieDto: {0}.", incommingMovie);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invalid ModelState received as parameter: {0}", ModelState);
            return BadRequest(ModelState);
        }
        var result = await _serviceManager.MovieService.PostMovie(incommingMovie);
        if (result is null)
        {
            _logger.LogWarning("Failed to create movie with title: {0}", incommingMovie.Title);
            return BadRequest("Failed to create movie.");
        }
        _logger.LogInformation("Successfully created movie with Id {0}.", result.Id);
        return CreatedAtAction("PostMovie", new { id = result.Id }, result);
    }

    /// <summary>
    /// Adds a new movie details entry for a specific movie to the database. Returns the created movie details with its assigned ID.
    /// </summary>
    /// <param name="movieId">The ID of the movie for which to add details.</param>
    /// <param name="details">The details to add.</param>
    /// <returns>A movie details entry.</returns>
    [HttpPost("{movieId}")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<MovieDetailsCreateDto>> PostMovieDetails(int movieId, MovieDetailsCreateDto details)
    {
        _logger.LogInformation("Creating Movie Details\nParams:\n MovieId {0}, DetailsDto: {1}.", movieId, details);
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invalid ModelState received as parameter: {0}", ModelState);
            return BadRequest(ModelState);
        }
        var result = await _serviceManager.MovieService.PostMovieDetails(movieId, details);
        if (result is null)
        {
            _logger.LogWarning("Failed to create movie details for movie ID: {0}", movieId);
            return BadRequest("Failed to create movie details.");
        }
        _logger.LogInformation("Successfully created movie details for movie with Id {0}.", movieId);
        return CreatedAtAction("PostMovieDetails", result);
    }

    /// <summary>
    /// Adds new information about a specific movie to an already existing movie, not including any details nor associated actors. Returns the updated movie with its assigned ID.
    /// </summary>
    /// <param name="movieId">The ID of the movie to update.</param>
    /// <param name="movieDto">The data for the updated movie.</param>
    /// <returns>Nothing.</returns>
    [HttpPut("{movieId}")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult> PutMovie(int movieId, MovieUpdateDto movieDto)
    {
        _logger.LogInformation("Updating Movie\nParams:\n MovieId: {0}, MovieDto: {1}.", movieId, movieDto);
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invalid ModelState received as parameter: {0}.", ModelState);
            return BadRequest(ModelState);
        }
        var result = await _serviceManager.MovieService.PutMovie(movieId, movieDto);
        if (!result)
        {
            _logger.LogWarning("Failed to update movie with Id: {0}.", movieId);
            return NotFound("Could not update movie.");
        }
        _logger.LogInformation("Successfully updated movie with Id {0}.", movieId);
        return NoContent();
    }

    /// <summary>
    /// Allows for partial updates to a specific movie by id, using a JSON Patch document. Returns no content if successful, or not found if the movie does not exist.
    /// </summary>
    /// <param name="movieId">The ID of the movie to update.</param>
    /// <param name="patchDoc">The JSON Patch document containing the updates.</param>
    /// <returns>Nothing.</returns>
    [HttpPatch("{movieId}")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult> PatchMovie(int movieId, [FromBody] JsonPatchDocument<MoviePatchDto> patchDocument)
    {
        _logger.LogInformation("Patching Movie\nParams:\n MovieId: {0}, Patch Document: {1}.", movieId, patchDocument);
        if (patchDocument is null)
        {
            _logger.LogWarning("Invalid JSON Patch document received as parameter for movie Id: {0}.", movieId);
            return BadRequest();
        }
        var movie = await _serviceManager.MovieService.GetMovie(movieId, true, false);

        if (movie is null)
        {
            _logger.LogWarning("Movie with Id {0} not found for patching.", movieId);
            return NotFound();
        }

        var movieDetails = await _serviceManager.MovieService.GetMovieDetails(movieId);

        var moviePatchDto = new MoviePatchDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Synopsis = movieDetails?.Synopsis,
            Language = movieDetails?.Language,
            Budget = movieDetails?.Budget
        };

        patchDocument.ApplyTo(moviePatchDto, ModelState);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invalid ModelState after applying JSON Patch document for movie Id: {0}. ModelState: {1}", movieId, ModelState);
            return BadRequest(ModelState);
        }
        if (!TryValidateModel(movie))
            return ValidationProblem(ModelState);

        await _serviceManager.MovieService.PatchMovie(movieId, moviePatchDto);

        _logger.LogInformation("Successfully patched movie with Id {0}.", movieId);
        return NoContent();
    }

    /// <summary>
    /// Removes a specific movie from the database by id. Returns no content if successful, or not found if the movie does not exist.
    /// </summary>
    /// <param name="movieId">The ID of the movie to delete.</param>
    /// <returns>Nothing.</returns>
    [HttpDelete("{movieId}")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult> DeleteMovie(int movieId)
    {
        _logger.LogInformation("Deleting Movie\nParams:\n MovieId: {0}", movieId);
        var result = await _serviceManager.MovieService.DeleteMovie(movieId);
        if (!result)
        {
            _logger.LogWarning("Failed to delete movie with Id: {0}.", movieId);
            return NotFound("Could not delete movie.");
        }
        _logger.LogInformation("Successfully deleted movie with Id {0}.", movieId);
        return NoContent();
    }

    /// <summary>
    /// Endpoint for fetching the names of all genres.
    /// </summary>
    /// <returns>A list of genres</returns>
    [HttpGet("genres")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<List<GenreDto>>> GetGenres()
    {
        _logger.LogInformation("Fetching Genres");
        var genres = await _serviceManager.MovieService.GetGenres();
        foreach (var genre in genres)
        {
            Console.WriteLine($"Genre: {genre.GenreId}, {genre.GenreName}");
        }
        _logger.LogInformation("Successfully fetched genres.");
        return Ok(genres);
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
        _logger.LogInformation("Getting random info from version 2 of the Movies Controller.\nParams:\n Name: {0}, Age: {1}.", name, age);
        StringBuilder result = new StringBuilder();
        if (name is not null) result.AppendLine($"Your name is {name}");
        if (age is not null) result.AppendLine($"Your age is {age}");
        return Ok(result.ToString());
    }
}
