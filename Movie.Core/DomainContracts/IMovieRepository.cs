using Movie.Core.DTO;
using Movie.Core.Model;
using Movie.Core.Pagination;

namespace Movie.Core.DomainContracts;

public interface IMovieRepository
{
    Task<PagedResult<VideoMovie>> GetMovies(string? genre, int? year, string? actor, int pageSize, int page);
    Task<VideoMovie?> GetMovie(int movieId, bool? withActors);
    Task<VideoMovie?> GetMovieDetails(int movieId);
    Task<VideoMovie?> PostMovie(MovieCreateDto incommingMovie);
    Task<MovieDetails?> PostMovieDetails(int movieId, MovieDetailsCreateDto details);
    Task<bool> PutMovie(int? movieId, MovieUpdateDto movieDto);
    Task<bool> DeleteMovie(int? movieId);
    Task<bool> AnyAsync(int id);
}
