using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.DTO;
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

    // GET: api/movies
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

    // GET: api/movies/5
    public async Task<VideoMovie?> GetMovie(int movieId, bool? withActors)
    {
        var movieQuery = _context.Movies.AsQueryable()
            .Where(m => m.Id == movieId);

        movieQuery = movieQuery
            .Include(m => m.Genre);

        if (withActors.HasValue)
        {
            movieQuery = movieQuery
                .Include(m => m.Actors);
        }

        var movie = await movieQuery.FirstOrDefaultAsync();

        if (movie is null)
            return null;

        return movie;
    }

    public async Task<MovieDetails?> GetMovieDetails(int movieId)
    {
        var movie = await _context.Movies
            .Where(m => m.Id == movieId)
            .Include(m => m.Details)
            .FirstOrDefaultAsync();
        
        if (movie is null || movie.Details is null)
            return null;

        return movie.Details;
    }

    // GET: api/movies/5/details
    public async Task<VideoMovie?> GetMovieWithDetails(int movieId)
    {
        var movie = await _context.Movies
            .Where(m => m.Id == movieId)
            .Include(m => m.Genre)
            .Include(m => m.Details)
            .Include(m => m.Actors)
            .Include(m => m.Reviews)
            .FirstAsync();

        if (movie is null)
            return null;

        return movie;
    }

    // POST: api/movies
    public async Task<VideoMovie?> PostMovie(MovieCreateDto incommingMovie)
    {
        var movieToCreate = new VideoMovie
        {
            Title = incommingMovie.Title,
            Year = incommingMovie.Year,
            Duration = incommingMovie.Duration,
            GenreId = incommingMovie.GenreId
        };

        int id = await _context.Genres.FindAsync(incommingMovie.GenreId) is null ? -1 : incommingMovie.GenreId;
        if (id == -1)
            return null;

        _context.Movies.Add(movieToCreate);

        return movieToCreate;
    }

    // POST: api/movies/5/details
    public async Task<MovieDetails?> PostMovieDetails(int movieId, MovieDetailsCreateDto details)
    {
        var movie = await _context.Movies
        .Include(m => m.Details)
        .FirstOrDefaultAsync(m => m.Id == movieId);

        if (movie is null)
            return null;
        if (movie.Details is not null)
            return null;

        MovieDetails md = new MovieDetails()
        {
            Synopsis = details.Synopsis,
            Language = details.Language,
            Budget = details.Budget,
            MovieId = movieId
        };

        movie.Details = md;
        _context.Movies.Update(movie);

        return md;
    }

    // PUT: api/movies/5
    public async Task<bool> PutMovie(int? movieId, MovieUpdateDto movieDto)
    {
        if (movieId != movieDto.Id)
            return false;

        var movie = await _context.Movies.FindAsync(movieId);
        if (movie is null)
            return false;

        var genre = await _context.Genres.FindAsync(movieDto.Genre);
        if (genre is null)
            return false;

        bool isUpdated = (movieDto.Title != null && movieDto.Title != movie.Title)
            || (movieDto.Year != null && movieDto.Year != movie.Year)
            || (movieDto.Duration != null && movieDto.Duration != movie.Duration)
            || (movieDto.Genre != null && movieDto.Genre != movie.GenreId);

        if (!isUpdated)
            return true;

        movie.Title = movieDto.Title ?? movie.Title;
        movie.Year = movieDto.Year ?? movie.Year;
        movie.Duration = movieDto.Duration ?? movie.Duration;
        movie.GenreId = movieDto.Genre ?? movie.GenreId;

        _context.Entry(movie).State = EntityState.Modified;

        return true;
    }

    public async Task<bool> PatchMovie(int? movieId, MoviePatchDto movieDto)
    {
        var movie = await _context.Movies
            .Include(m => m.Genre)
            .Include(m => m.Details)
            .FirstOrDefaultAsync(m => m.Id == movieId);

        if (movie is null)
            return false;

        movie.Title = movieDto.Title ?? movie.Title;
        movie.Year = movieDto.Year ?? movie.Year;
        movie.Duration = movieDto.Duration ?? movie.Duration;
        //movie.GenreId = movieDto.GenreId ?? movie.GenreId;

        if (movie.Details is not null)
        {
            movie.Details.Synopsis = movieDto.Synopsis ?? movie.Details.Synopsis;
            movie.Details.Language = movieDto.Language ?? movie.Details.Language;
            movie.Details.Budget = movieDto.Budget ?? movie.Details.Budget;
        }

        _context.Entry(movie).State = EntityState.Modified;

        return true;
    }

    // DELETE: api/movies/5
    public async Task<bool> DeleteMovie(int? movieId)
    {
        var movie = await _context.Movies.FindAsync(movieId);
        if (movie is null)
            return false;

        _context.Movies.Remove(movie);

        return true;
    }

    public async Task<bool> AnyAsync(int id)
    {
        return await _context.Movies.AnyAsync(e => e.Id == id);
    }
}
