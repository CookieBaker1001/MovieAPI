using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.DTO;
using Movie.Core.Exceptions;
using Movie.Core.Model;
using Movie.Core.Pagination;
using Movie.Data.Context;

namespace Movie.Data.Repositories;

public class MovieRepository : IMovieRepository
{
    private readonly MovieAPIContext _context;
    public MovieRepository(MovieAPIContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<VideoMovie>> GetMovies(
        string? genre, int? year, string? actor, int pageSize, int page)
    {
        var moviesQuery = _context.Movies.AsQueryable();

        if (genre is not null)
        {
            moviesQuery = moviesQuery
                .Where(m => (m.Details != null && m.Genre.GenreName == genre));
        }
        if (year is not null)
        {
            moviesQuery = moviesQuery
                .Where(m => m.Year == year);
        }
        if (actor is not null)
        {
            moviesQuery = moviesQuery
                .Where(m => m.Actors.Any(a => a.Name.Contains(actor)));
        }

        moviesQuery = moviesQuery
            .Include(m => m.Genre);

        int totalCount = await moviesQuery.CountAsync();

        var movies = await moviesQuery
            .OrderBy(m => m.Id)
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

        var pagedResult = new PagedResult<VideoMovie>
        {
            Meta = meta,
            Data = movies
        };

        return pagedResult;
    }

    public async Task<VideoMovie> GetMovie(int movieId, bool? withDetails, bool? withActors)
    {
        var movieQuery = _context.Movies.AsQueryable()
            .Where(m => m.Id == movieId);

        movieQuery = movieQuery
            .Include(m => m.Genre);

        if (withDetails.HasValue && withDetails.Value)
            movieQuery = movieQuery
                .Include(m => m.Details);

        if (withActors.HasValue && withActors.Value)
            movieQuery = movieQuery
                .Include(m => m.Actors);

        var movie = await movieQuery.FirstOrDefaultAsync();

        return movie!;
    }

    public async Task<MovieDetails> GetMovieDetails(int movieId)
    {
        var movie = await _context.Movies
            .Where(m => m.Id == movieId)
            .Include(m => m.Details)
            .FirstOrDefaultAsync();
        
        if (movie is null || movie.Details is null)
            throw new NotFoundException($"Movie with id {movieId} was not found to have any details.");

        return movie.Details;
    }

    public async Task<VideoMovie> GetMovieWithDetails(int movieId)
    {
        var movie = await _context.Movies
            .Where(m => m.Id == movieId)
            .Include(m => m.Genre)
            .Include(m => m.Details)
            .Include(m => m.Actors)
            .Include(m => m.Reviews)
            .FirstAsync();

        return movie;
    }

    public async Task<VideoMovie> PostMovie(VideoMovie incommingMovie)
    {
        _context.Movies.Add(incommingMovie);

        return incommingMovie;
    }

    public async Task<MovieDetails> PostMovieDetails(int movieId, MovieDetails details)
    {
        var movie = await _context.Movies.FindAsync(movieId);
        movie!.Details = details;
        _context.Movies.Update(movie);

        return details;
    }

    public async Task<bool> DeleteMovie(int? movieId)
    {
        var movie = await _context.Movies.FindAsync(movieId);

        _context.Movies.Remove(movie!);

        return true;
    }

    public async Task<bool> AnyAsync(int id)
    {
        return await _context.Movies.AnyAsync(e => e.Id == id);
    }

    public async Task<List<Genre>> GetGenres()
    {
        var genres = await _context.Genres.ToListAsync();
        return genres.Select(g => new Genre
        {
            Id = g.Id,
            GenreName = g.GenreName
        }).ToList();
    }

    public async Task<Genre?> GetGenre(int genreId)
    {
        var genre = await _context.Genres.FindAsync(genreId);
        if (genre is null) return null;
        return new Genre
        {
            Id = genre.Id,
            GenreName = genre.GenreName
        };
    }
}
