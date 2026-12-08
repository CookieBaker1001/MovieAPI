using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DTO;
using Movie.Core.DomainContracts;
using Movie.Service.Contracts;
using Movie.Core.Pagination;

namespace MovieAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly IServiceManager _serviceManager;
    public ActorsController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }

    // GET: api/actors
    // Get all actors
    [HttpGet]
    public async Task<ActionResult<PagedResult<ActorDto>>> GetActors(
        [FromQuery] string? name, int? birthYear, int pageSize = 10, int page = 1)
    {
        var result = await _serviceManager.ActorService.GetActors(name, birthYear, pageSize, page);
        return Ok(result);
    }

    // GET: api/actors/5
    // Get a specific actor by id
    [HttpGet("{actorId}")]
    public async Task<ActionResult<ActorDto>> GetActor(int actorId, [FromQuery] bool? withMovies)
    {
        var result = await _serviceManager.ActorService.GetActor(actorId, withMovies);
        if (result is null)
            return NotFound("Could not find the specified actor.");
        return Ok(result);
    }

    // POST: api/movies/5/actors/3
    // Add an actor to a movie
    [HttpPost("{movieId}/actors/{actorId}")]
    public async Task<ActionResult> AddActorToMovie(int movieId, int actorId)
    {
        var result = await _serviceManager.ActorService.AddActorToMovie(movieId, actorId);
        if (!result)
            return NotFound("Could not add actor to movie.");
        return Ok();
    }

    // POST: api/actors
    // Post a new actor
    [HttpPost]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto actorDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var result = await _serviceManager.ActorService.PostActor(actorDto);
        return CreatedAtAction("PostActor", new { id = result.Id }, actorDto);
    }

    // PUT: api/actors/5
    // Update a specific actor by id
    [HttpPut("{actorId}")]
    public async Task<IActionResult> PutActor(int? actorId, ActorUpdateDto actorDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var result = await _serviceManager.ActorService.PutActor(actorId, actorDto);
        if (!result)
            return NotFound("Could not update the specified actor.");
        return NoContent();
    }

    // DELETE: api/actors/5
    // Delete a specific actor by id
    [HttpDelete("{actorId}")]
    public async Task<IActionResult> DeleteActor(int? actorId)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var result = await _serviceManager.ActorService.DeleteActor(actorId);
        if (!result)
            return NotFound("Could not delete the specified actor.");
        return NoContent();
    }
}
