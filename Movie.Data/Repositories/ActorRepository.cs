using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.DTO;
using Movie.Core.Model;
using Movie.Core.Pagination;
using Movie.Data.Context;

namespace Movie.Data.Repositories;

public class ActorRepository : IActorRepository
{
    private readonly MovieAPIContext _context;
    public ActorRepository(MovieAPIContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Actor>> GetActors(string? name, int? birthYear, 
        int pageSize, int page)
    {
        var actorsQuery = _context.Actors
            .AsQueryable();

        if (name is not null)
        {
            actorsQuery = actorsQuery
                .Where(a => a.Name.Contains(name));
        }
        if (birthYear.HasValue)
        {
            actorsQuery = actorsQuery
                .Where(a => a.BirthYear == birthYear.Value);
        }

        int totalCount = await actorsQuery.CountAsync();

        var actors = await actorsQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var meta = new MetaData
        {
            CurrentPage = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        };

        var pagedResult = new PagedResult<Actor>
        {
            Meta = meta,
            Data = actors
        };

        return pagedResult;
    }

    public async Task<Actor> GetActor(int actorId, bool? withMovies)
    {
        var actorQuery = _context.Actors.AsQueryable();

        if (withMovies.HasValue && withMovies == true) 
        {
            actorQuery = actorQuery.Include(a => a.Movies);
        }

        var actor = await actorQuery.FirstOrDefaultAsync(a => a.Id == actorId);
        return actor!;
    }

    public async Task<bool> AddActorToMovie(int movieId, int actorId)
    {
        var movie = await _context.Movies
            .Where(m => m.Id == movieId)
            .Include(m => m.Actors)
            .FirstOrDefaultAsync();

        if (movie is null)
            return false;

        var actor = await _context.Actors.FindAsync(actorId);
        if (actor is null)
            return false;

        movie.Actors.Add(actor);

        return true;
    }

    public async Task<Actor> PostActor(Actor actor)
    {
        _context.Actors.Add(actor);

        return actor;
    }

    public async Task<bool> PutActor(int actorId, Actor actor)
    {
        var actorToUpdate = await _context.Actors.FindAsync(actorId);

        actorToUpdate!.Name = actor.Name;
        actorToUpdate.BirthYear = actor.BirthYear;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteActor(int actorId)
    {
        var actor = await _context.Actors.FindAsync(actorId);

        _context.Actors.Remove(actor!);

        return true;
    }

    public async Task<bool> AnyAsync(int actorId)
    {
        return await _context.Actors.AnyAsync(e => e.Id == actorId);
    }
}
