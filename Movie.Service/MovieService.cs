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

        return new PagedResult<MovieDto>
        {
            Meta = pageResult.Meta,
            Data = pageResult.Data.Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Duration = m.Duration
            }).ToList()
        };

        //var movieDtos = movies.Select(m => new MovieDto
        //{
        //    Id = m.Id,
        //    Title = m.Title,
        //    Year = m.Year,
        //    Duration = m.Duration
        //});
        //return movieDtos;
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
            Duration = movie.Duration
        };

        return movieDto;
    }

    public async Task<MovieSummaryDto?> GetMovieDetails(int movieId)
    {
        var movieWithDetails = await _unitOfWork.Movies.GetMovieDetails(movieId);

        if (movieWithDetails is null)
            return null;

        var movieDetailDto = new MovieSummaryDto {
            Title = movieWithDetails.Title,
            Year = movieWithDetails.Year,
            Duration = movieWithDetails.Duration,
            Genres = movieWithDetails.Details?.Genres.Select(g => new GenreDto
            {
                Id = g.Id,
                GenreName = g.GenreName
            }).ToList() ?? new List<GenreDto>(),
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

    public async Task<MovieDto> PostMovie(MovieCreateDto incommingMovie)
    {
        var movie = await _unitOfWork.Movies.PostMovie(incommingMovie);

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
        var detailsToReturn = await _unitOfWork.Movies.PostMovieDetails(movieId, details);

        if (detailsToReturn is null)
            return null;

        var movieDetailsCreateDto = new MovieDetailsCreateDto
        {
            Genres = detailsToReturn?.Genres.Select(g => new GenreDto
            {
                Id = g.Id,
                GenreName = g.GenreName
            }).ToList() ?? new List<GenreDto>(),
            Synopsis = detailsToReturn.Synopsis,
            Language = detailsToReturn.Language,
            Budget = detailsToReturn.Budget
        };

        return movieDetailsCreateDto;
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
