using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Movie.Core.DTO;
using Movie.Core.Pagination;
using Movie.Service.Contracts;
using System.Text;

namespace MovieAPI.Controllers;

/// <summary>
/// Controller for managing actors in the MovieAPI. Provides endpoints for retrieving, creating, updating, and deleting actors, as well as retrieving actor details and associated movies.
/// </summary>
[ApiController]
[Route("api/v{version:ApiVersion}/[controller]")]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Authorize]
public class ActorsController : ControllerBase
{
    private readonly IServiceManager _serviceManager;
    private readonly ILogger<ActorsController> _logger;

    /// <summary>
    /// Allows the controller to access the service layer for actor-related operations.
    /// </summary>
    /// <param name="serviceManager">An instance of the service manager.</param>
    /// <param name="logger">An instance of the logger.</param>
    public ActorsController(IServiceManager serviceManager, ILogger<ActorsController> logger)
    {
        _serviceManager = serviceManager;
        _logger = logger;
    }

    /// <summary>
    /// Gets a list of actors with optional filtering by name and birth year. Supports pagination with page size and page number parameters.
    /// </summary>
    /// <param name="name">The name of the actor to filter by.</param>
    /// <param name="birthYear">The birth year of the actor to filter by.</param>
    /// <param name="pageSize">The number of actors to return per page.</param>
    /// <param name="page">The page number to return.</param>
    /// <returns>A list of actors with added metadata.</returns>
    [HttpGet]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<PagedResult<ActorDto>>> GetActors(
        [FromQuery] string? name, int? birthYear, int pageSize = 10, int page = 1)
    {
        _logger.LogInformation("Fetching actors\nParams:\n Name: {0}, Birth Year: {1}, Page Size: {2}, Page: {3}", name, birthYear, pageSize, page);
        var result = await _serviceManager.ActorService.GetActors(name, birthYear, pageSize, page);
        
        _logger.LogInformation("Successfully fetched actors.");
        return Ok(result);
    }

    /// <summary>
    /// Gets a specific actor by id, with optional inclusion of movies.
    /// </summary>
    /// <param name="actorId">The ID of the actor of interest.</param>
    /// <param name="withMovies">Do you want to include the movies that this actor has appeared in?</param>
    /// <returns>An actor.</returns>
    [HttpGet("{actorId}")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<ActorDto>> GetActor(int actorId, [FromQuery] bool? withMovies)
    {
        _logger.LogInformation("Fetching actor\nParams:\n ActorId: {0}, Include Movies?: {1}", actorId, withMovies);
        var result = await _serviceManager.ActorService.GetActor(actorId, withMovies);
        if (result is null)
        {
            _logger.LogWarning("Actor with ID {0} not found.", actorId);
            return NotFound("Could not find the specified actor.");
        }
        _logger.LogInformation("Successfully fetched actor with Id {0}.", actorId);
        return Ok(result);
    }

    /// <summary>
    /// Assigns an existing actor to the cast of an existing movie. Returns no content if successful, or not found if the actor or movie does not exist.
    /// </summary>
    /// <param name="movieId">The ID of the movie in which the actor should be assigned.</param>
    /// <param name="actorId">The ID of the actor to assign.</param>
    /// <returns>Nothing.</returns>
    [HttpPost("{movieId}/actors/{actorId}")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult> AddActorToMovie(int movieId, int actorId)
    {
        _logger.LogInformation("Adding actor to movie\nParams:\n MovieId {0} ActorId: {1}.", actorId, movieId);
        var result = await _serviceManager.ActorService.AddActorToMovie(movieId, actorId);
        if (!result)
        {
            _logger.LogWarning("Failed to add actor with Id {0} to movie with Id {1}.", actorId, movieId);
            return NotFound("Could not add actor to movie.");
        }
        _logger.LogInformation("Successfully added actor with Id {0} to movie with Id {1}.", actorId, movieId);
        return Ok();
    }

    /// <summary>
    /// Creates a new actor in the database. Returns the created actor with its assigned ID.
    /// </summary>
    /// <param name="actorDto">The data for the new actor.</param>
    /// <returns>An actor.</returns>
    [HttpPost]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto actorDto)
    {
        _logger.LogInformation("Creating new actor\nParams:\n Name: {0}, Birth Year: {1}.", actorDto.Name, actorDto.BirthYear);
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invalid ModelState received as parameter: {0}", ModelState);
            return BadRequest(ModelState);
        }
        var result = await _serviceManager.ActorService.PostActor(actorDto);
        _logger.LogInformation("Successfully created actor with Id {0}.", result.Id);
        return CreatedAtAction("PostActor", new { id = result.Id }, actorDto);
    }

    /// <summary>
    /// Adds new information about a specific actor to an already existing actor. Returns the updated actor with its assigned ID.
    /// </summary>
    /// <param name="actorId">The ID of the actor to update.</param>
    /// <param name="actorDto">The data for the updated actor.</param>
    /// <returns>Nothing.</returns>
    [HttpPut("{actorId}")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult> PutActor(int actorId, ActorUpdateDto actorDto)
    {
        _logger.LogInformation("Updating actor\nParams:\n ActorId: {0}, ActorDto: Name: {1}, Birth Year: {2}.", actorId, actorDto.Name, actorDto.BirthYear);
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invalid ModelState received as parameter: {0}", ModelState);
            return BadRequest(ModelState);
        }
        var result = await _serviceManager.ActorService.PutActor(actorId, actorDto);
        if (!result)
        {
            _logger.LogWarning("Failed to update actor with Id {0}.", actorId);
            return NotFound("Could not update the specified actor.");
        }
        _logger.LogInformation("Successfully updated actor with Id {0}.", actorId);
        return NoContent();
    }

    /// <summary>
    /// Removes a specific actor from the database by id. Returns no content if successful, or not found if the actor does not exist.
    /// </summary>
    /// <param name="actorId">The ID of the actor to delete.</param>
    /// <returns>Nothing.</returns>
    [HttpDelete("{actorId}")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult> DeleteActor(int actorId)
    {
        _logger.LogInformation("Deleting actor\nParams:\n ActorId: {0}.", actorId);
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invalid ModelState received as parameter: {0}", ModelState);
            return BadRequest(ModelState);
        }
        var result = await _serviceManager.ActorService.DeleteActor(actorId);
        if (!result)
        {
            _logger.LogWarning("Failed to delete actor with Id {0}.", actorId);
            return NotFound("Could not delete the specified actor.");
        }
        _logger.LogInformation("Successfully deleted actor with Id {0}.", actorId);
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
        _logger.LogInformation("Getting random info from version 2 of the Actors Controller.\nParams:\n Name: {0}, Age: {1}.", name, age);
        StringBuilder result = new StringBuilder();
        result.AppendLine($"Hello from version 2 of the Actors Controller!");
        if (name is not null) result.AppendLine($"Your name is {name}");
        if (age is not null) result.AppendLine($"Your age is {age}");
        return Ok(result.ToString());
    }
}
