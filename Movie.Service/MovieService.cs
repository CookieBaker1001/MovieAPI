using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTO;

namespace Movie.Services;

internal class MovieService : IMovieService
{
    private readonly IUnitOfWork _unitOfWork;
    public MovieService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<MovieDto>> GetMovies(string? genre, int? year, string? actor)
    {
        var movies = await _unitOfWork.Movies.GetMovies(genre, year, actor);
        return movies;
    }

    public async Task<IMovieDto?> GetMovie(int movieId, bool? withActors)
    {
        var movie = await _unitOfWork.Movies.GetMovie(movieId, withActors);
        return movie;
    }

    public async Task<MovieDetailDto?> GetMovieDetails(int movieId)
    {
        var movieDetails = await _unitOfWork.Movies.GetMovieDetails(movieId);
        return movieDetails;
    }

    public async Task<MovieDto> PostMovie(MovieCreateDto incommingMovie)
    {
        var movie = await _unitOfWork.Movies.PostMovie(incommingMovie);
        return movie;
    }

    public async Task<DetailsCreateDto?> PostMovieDetails(int movieId, DetailsCreateDto details)
    {
        var detailsToReturn = await _unitOfWork.Movies.PostMovieDetails(movieId, details);
        return detailsToReturn;
    }

    public async Task<bool> PutMovie(int? movieId, MovieUpdateDto movieDto)
    {
        var result = await _unitOfWork.Movies.PutMovie(movieId, movieDto);
        return result;
    }

    public async Task<bool> DeleteMovie(int? movieId)
    {
        var result = await _unitOfWork.Movies.DeleteMovie(movieId);
        return result;
    }
}
