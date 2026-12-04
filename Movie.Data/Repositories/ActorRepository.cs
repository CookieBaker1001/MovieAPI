using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.DTO;
using Movie.Core.Model;
using Movie.Data.Context;

namespace Movie.Data.Repositories;

public class ActorRepository : IActorRepository
{
    private readonly MovieAPIContext _context;
    public ActorRepository(MovieAPIContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Actor>> GetActors(string? name, int? birthYear)
    {
        var actorsQuery = _context.Actors.AsQueryable();

        if (name is not null)
        {
            actorsQuery = actorsQuery.Where(a => a.Name.Contains(name));
        }
        if (birthYear.HasValue)
        {
            actorsQuery = actorsQuery.Where(a => a.BirthYear == birthYear.Value);
        }

        var actors = await actorsQuery.ToListAsync();

        //List<ActorDto> actors = await actorsQuery.Select(a => new ActorDto
        //{
        //    Id = a.Id,
        //    Name = a.Name,
        //    BirthYear = a.BirthYear
        //}).ToListAsync();

        return actors;
    }

    public async Task<Actor?> GetActor(int actorId, bool? withMovies)
    {
        var actorQuery = _context.Actors.AsQueryable();

        if (withMovies.HasValue && withMovies == true) 
        {
            actorQuery = actorQuery.Include(a => a.Movies);
        }

        var actor = await actorQuery.FirstOrDefaultAsync(a => a.Id == actorId);
        return actor;

        //var actor = await _context.Actors.FindAsync(actorId);

        //if (actor is null)
        //    return null;

        //if (withMovies.HasValue && withMovies.Value)
        //{
        //    var movies = await _context.Movies
        //        .Where(m => m.Actors.Any(a => a.Id == actorId))
        //        .ToListAsync();
        //    List<MovieDto> moviesDto = movies.Select(m => new MovieDto
        //    {
        //        Id = m.Id,
        //        Title = m.Title,
        //        Year = m.Year,
        //        Duration = m.Duration
        //    }).ToList();
        //    var actorWithMoviesToReturn = new ActorWithMoviesDto
        //    {
        //        Id = actor.Id,
        //        Name = actor.Name,
        //        BirthYear = actor.BirthYear,
        //        Movies = moviesDto
        //    };

        //    return actorWithMoviesToReturn;
        //}

        //ActorDto actorToReturn = new ActorDto
        //{
        //    Id = actor.Id,
        //    Name = actor.Name,
        //    BirthYear = actor.BirthYear
        //};

        //return actorToReturn;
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
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<Actor> PostActor(ActorCreateDto actorDto)
    {
        var actor = new Actor
        {
            Name = actorDto.Name,
            BirthYear = actorDto.BirthYear
        };
        _context.Actors.Add(actor);
        await _context.SaveChangesAsync();

        return actor;

        //var actorToReturn = new ActorDto
        //{
        //    Id = actor.Id,
        //    Name = actor.Name,
        //    BirthYear = actor.BirthYear
        //};

        //return actorToReturn;
    }

    public async Task<bool> PutActor(int? actorId, ActorUpdateDto actorDto)
    {
        if (actorId != actorDto.Id)
            return false;

        var actor = await _context.Actors.FindAsync(actorId);
        if (actor is null)
            return false;

        bool isUpdated = (actorDto.Name != null && actorDto.Name != actor.Name)
            || (actorDto.BirthYear != null && actorDto.BirthYear != actor.BirthYear);
        if (!isUpdated)
            return true;

        actor.Name = actorDto.Name ?? actor.Name;
        actor.BirthYear = actorDto.BirthYear ?? actor.BirthYear;

        _context.Entry(actor).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await AnyAsync(actorId.Value))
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

    public async Task<bool> DeleteActor(int? actorId)
    {
        var actor = await _context.Actors.FindAsync(actorId);
        if (actor == null)
        {
            return false;
        }

        _context.Actors.Remove(actor);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> AnyAsync(int actorId)
    {
        return await _context.Actors.AnyAsync(e => e.Id == actorId);
    }
}
