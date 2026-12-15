using Movie.Core.DTO;
using Movie.Core.Pagination;

namespace Movie.Service.Contracts.Services;

public interface IMovieService
{
    Task<PagedResult<MovieDto>> GetMovies(string? genre, int? year, string? actor, int pageSize, int page);
    Task<MovieDto> GetMovie(int movieId, bool? withDetails, bool? withActors);
    Task<MovieDetailsDto> GetMovieDetails(int movieId);
    Task<MovieSummaryDto> GetMovieSummary(int movieId);
    Task<MovieDto> PostMovie(MovieCreateDto incommingMovie);
    Task<MovieDetailsCreateDto> PostMovieDetails(int movieId, MovieDetailsCreateDto details);
    Task<bool> PutMovie(int movieId, MovieUpdateDto movieDto);
    Task<bool> PatchMovie(int movieId, MoviePatchDto movieDto);
    Task<bool> DeleteMovie(int movieId);
    Task<List<GenreDto>> GetGenres();
}
