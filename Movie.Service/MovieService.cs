using Movie.Service.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTO;
using Movie.Core.Model;
using Movie.Core.Pagination;

namespace Movie.Services;

internal class MovieService : IMovieService
{
    private readonly IUnitOfWork _unitOfWork;
    public MovieService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<MovieDto>> GetMovies(
        string? genre, int? year, string? actor, int pageSize, int page)
    {
        var pageResult = await _unitOfWork.Movies.GetMovies(genre, year, actor, Math.Clamp(pageSize, 1, 100), page);

        var pagedResultToReturn = new PagedResult<MovieDto>
        {
            Meta = pageResult.Meta,
            Data = pageResult.Data.Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Duration = m.Duration,
                Genre = m.Genre.GenreName
            }).ToList() ?? new List<MovieDto>()
        };

        return pagedResultToReturn;
    }

    public async Task<MovieDto?> GetMovie(int movieId, bool? withActors)
    {
        var movie = await _unitOfWork.Movies.GetMovie(movieId, withActors);

        if (movie is null)
            return null;

        var movieDto = new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Genre = movie.Genre.GenreName
        };

        if (withActors is true)
        {
            movieDto.Actors = movie.Actors?.Select(a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            }).ToList() ?? new List<ActorDto>();
        }

        return movieDto;
    }

    public async Task<MovieDetailsDto?> GetMovieDetails(int movieId)
    {
        var movieDetails = await _unitOfWork.Movies.GetMovieDetails(movieId);
        
        if (movieDetails is null)
            return null;

        var movieDetailDto = new MovieDetailsDto
        {
            Synopsis = movieDetails.Synopsis,
            Language = movieDetails.Language,
            Budget = movieDetails.Budget
        };
        return movieDetailDto;
    }

    public async Task<MovieSummaryDto?> GetMovieSummary(int movieId)
    {
        var movieWithDetails = await _unitOfWork.Movies.GetMovieWithDetails(movieId);

        if (movieWithDetails is null)
            return null;

        var movieDetailDto = new MovieSummaryDto {
            Title = movieWithDetails.Title,
            Year = movieWithDetails.Year,
            Duration = movieWithDetails.Duration,
            Genre = movieWithDetails.Genre.GenreName,
            Synopsis = movieWithDetails.Details?.Synopsis,
            Language = movieWithDetails.Details?.Language,
            Budget = movieWithDetails.Details?.Budget,
            Actors = movieWithDetails.Actors.Select(a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            }).ToList(),
            Reviews = movieWithDetails.Reviews.Select(r => new ReviewDto
            {
                ReviewerName = r.ReviewerName,
                Rating = r.Rating,
                Comment = r.Comment
            }).ToList()
        };

        return movieDetailDto;
    }

    public async Task<MovieDto?> PostMovie(MovieCreateDto incommingMovie)
    {
        var movie = await _unitOfWork.Movies.PostMovie(incommingMovie);

        if (movie is null)
            return null;

        await _unitOfWork.CompleteAsync();

        var movieDto = new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration
        };

        return movieDto;
    }

    public async Task<MovieDetailsCreateDto?> PostMovieDetails(int movieId, MovieDetailsCreateDto details)
    {
        var movieDetails = await _unitOfWork.Movies.PostMovieDetails(movieId, details);

        if (movieDetails is null)
            return null;

        await _unitOfWork.CompleteAsync();

        var movieDetailsCreateDto = new MovieDetailsCreateDto
        {
            Synopsis = movieDetails.Synopsis,
            Language = movieDetails.Language,
            Budget = movieDetails.Budget
        };

        return movieDetailsCreateDto;
    }

    public async Task<bool> PutMovie(int? movieId, MovieUpdateDto movieDto)
    {
        var result = await _unitOfWork.Movies.PutMovie(movieId, movieDto);
        if (result) await _unitOfWork.CompleteAsync();
        return result;
    }

    public async Task<bool> PatchMovie(int? movieId, MoviePatchDto movieDto)
    {
        var result = await _unitOfWork.Movies.PatchMovie(movieId, movieDto);
        if (result) await _unitOfWork.CompleteAsync();
        return result;
    }

    public async Task<bool> DeleteMovie(int? movieId)
    {
        var result = await _unitOfWork.Movies.DeleteMovie(movieId);
        if (result) await _unitOfWork.CompleteAsync();
        return result;
    }
}
