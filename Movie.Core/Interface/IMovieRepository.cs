namespace Movie.Core.DTO;

public interface IMovieRepository
{
    Task<IEnumerable<MovieDto>> GetMovies(string? genre, int? year, string? actor);
    Task<MovieDto?> GetMovie(int movieId, bool? withActors);
    Task<MovieDetailDto?> GetMovieDetails(int movieId);
    Task<MovieDto> PostMovie(MovieCreateDto incommingMovie);
    Task<DetailsCreateDto?> PostMovieDetails(int movieId, DetailsCreateDto details);
    Task<bool> PutMovie(int? movieId, MovieUpdateDto movieDto);
    Task<bool> DeleteMovie(int? movieId);
}
