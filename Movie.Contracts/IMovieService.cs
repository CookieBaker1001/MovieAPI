using Movie.Core.DTO;

namespace Movie.Contracts;

public interface IMovieService
{
    Task<IEnumerable<MovieDto>> GetMovies(string? genre, int? year, string? actor);
    Task<MovieDto?> GetMovie(int movieId, bool? withActors);
    Task<MovieSummaryDto?> GetMovieDetails(int movieId);
    Task<MovieDto> PostMovie(MovieCreateDto incommingMovie);
    Task<MovieDetailsCreateDto?> PostMovieDetails(int movieId, MovieDetailsCreateDto details);
    Task<bool> PutMovie(int? movieId, MovieUpdateDto movieDto);
    Task<bool> DeleteMovie(int? movieId);
}
