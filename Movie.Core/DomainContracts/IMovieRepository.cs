using Movie.Core.DTO;

namespace Movie.Core.DomainContracts;

public interface IMovieRepository
{
    Task<IEnumerable<MovieDto>> GetMovies(string? genre, int? year, string? actor);
    Task<IMovieDto?> GetMovie(int movieId, bool? withActors);
    Task<MovieDetailDto?> GetMovieDetails(int movieId);
    Task<bool> AnyAsync(int id);
    Task<MovieDto> PostMovie(MovieCreateDto incommingMovie);
    Task<DetailsCreateDto?> PostMovieDetails(int movieId, DetailsCreateDto details);
    Task<bool> PutMovie(int? movieId, MovieUpdateDto movieDto);
    Task<bool> DeleteMovie(int? movieId);
}
