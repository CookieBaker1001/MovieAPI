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
/// Controller for managing actors in the MovieAPI. Provides endpoints for retrieving, creating, updating, and deleting actors, as well as retrieving actor details and associated movies.
/// </summary>
[ApiController]
[Route("api/v{version:ApiVersion}/[controller]")]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
public class ActorsController : ControllerBase
{
    private readonly IServiceManager _serviceManager;

    /// <summary>
    /// Allows the controller to access the service layer for actor-related operations.
    /// </summary>
    /// <param name="serviceManager">An instance of the service manager.</param>
    public ActorsController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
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
        var result = await _serviceManager.ActorService.GetActors(name, birthYear, pageSize, page);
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
        var result = await _serviceManager.ActorService.GetActor(actorId, withMovies);
        if (result is null)
            return NotFound("Could not find the specified actor.");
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
        var result = await _serviceManager.ActorService.AddActorToMovie(movieId, actorId);
        if (!result)
            return NotFound("Could not add actor to movie.");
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
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var result = await _serviceManager.ActorService.PostActor(actorDto);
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
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var result = await _serviceManager.ActorService.PutActor(actorId, actorDto);
        if (!result)
            return NotFound("Could not update the specified actor.");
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
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var result = await _serviceManager.ActorService.DeleteActor(actorId);
        if (!result)
            return NotFound("Could not delete the specified actor.");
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
        result.AppendLine($"Hello from version 2 of the Actors Controller!");
        if (name is not null) result.AppendLine($"Your name is {name}");
        if (age is not null) result.AppendLine($"Your age is {age}");
        return Ok(result.ToString());
    }
}
