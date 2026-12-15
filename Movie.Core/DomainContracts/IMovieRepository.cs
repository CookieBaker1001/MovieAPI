using Movie.Core.DTO;
using Movie.Core.Model;
using Movie.Core.Pagination;

namespace Movie.Core.DomainContracts;

public interface IMovieRepository
{
    Task<PagedResult<VideoMovie>> GetMovies(string? genre, int? year, string? actor, int pageSize, int page);
    Task<VideoMovie> GetMovie(int movieId, bool? withDetails, bool? withActors);
    Task<MovieDetails> GetMovieDetails(int movieId);
    Task<VideoMovie> GetMovieWithDetails(int movieId);
    Task<VideoMovie> PostMovie(VideoMovie incommingMovie);
    Task<MovieDetails> PostMovieDetails(int movieId, MovieDetails details);
    Task<bool> DeleteMovie(int? movieId);
    Task<bool> AnyAsync(int id);
    Task<List<Genre>> GetGenres();
    Task<Genre?> GetGenre(int genreId);
}
