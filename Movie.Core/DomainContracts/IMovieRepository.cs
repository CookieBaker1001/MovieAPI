using Movie.Core.DTO;
using Movie.Core.Model;

namespace Movie.Core.DomainContracts;

public interface IMovieRepository
{
    Task<IEnumerable<VideoMovie>> GetMovies(string? genre, int? year, string? actor);
    Task<VideoMovie?> GetMovie(int movieId, bool? withActors);
    Task<VideoMovie?> GetMovieDetails(int movieId);
    Task<VideoMovie> PostMovie(MovieCreateDto incommingMovie);
    Task<MovieDetails?> PostMovieDetails(int movieId, MovieDetailsCreateDto details);
    Task<bool> PutMovie(int? movieId, MovieUpdateDto movieDto);
    Task<bool> DeleteMovie(int? movieId);
    Task<bool> AnyAsync(int id);
}
