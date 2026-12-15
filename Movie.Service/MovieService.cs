using Movie.Core.DomainContracts;
using Movie.Core.DTO;
using Movie.Core.Model;
using Movie.Core.Pagination;
using Movie.Core.Exceptions;
using Movie.Service.Contracts.Services;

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

    public async Task<MovieDto> GetMovie(int movieId, bool? withDetails, bool? withActors)
    {
        if (!await _unitOfWork.Movies.AnyAsync(movieId))
            throw new NotFoundException($"Movie with id {movieId} was not found.");

        var movie = await _unitOfWork.Movies.GetMovie(movieId, withDetails, withActors);

        var movieDto = new MovieDto
        {
            Id = movie!.Id,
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

    public async Task<MovieDetailsDto> GetMovieDetails(int movieId)
    {
        if (!await _unitOfWork.Movies.AnyAsync(movieId))
            throw new NotFoundException($"Movie with id {movieId} was not found to have any details.");

        var movieDetails = await _unitOfWork.Movies.GetMovieDetails(movieId);

        var movieDetailDto = new MovieDetailsDto
        {
            Synopsis = movieDetails!.Synopsis,
            Language = movieDetails.Language,
            Budget = movieDetails.Budget
        };
        return movieDetailDto;
    }

    public async Task<MovieSummaryDto> GetMovieSummary(int movieId)
    {
        if (!await _unitOfWork.Movies.AnyAsync(movieId))
            throw new NotFoundException($"Movie with id {movieId} was not found.");

        var movieWithDetails = await _unitOfWork.Movies.GetMovieWithDetails(movieId);

        var movieDetailDto = new MovieSummaryDto {
            Title = movieWithDetails!.Title,
            Year = movieWithDetails.Year,
            Duration = movieWithDetails.Duration,
            Genre = movieWithDetails.Genre.GenreName,
            Synopsis = movieWithDetails.Details?.Synopsis ?? null,
            Language = movieWithDetails.Details?.Language ?? null,
            Budget = movieWithDetails.Details?.Budget ?? null,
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
        Genre? genre = await _unitOfWork.Movies.GetGenre(incommingMovie.GenreId);
        if (genre is null)
            throw new BadRequestException($"Genre with id {incommingMovie.GenreId} does not exist.");

        var movieToCreate = new VideoMovie
        {
            Title = incommingMovie.Title,
            Year = incommingMovie.Year,
            Duration = incommingMovie.Duration,
            GenreId = incommingMovie.GenreId
        };

        var movie = await _unitOfWork.Movies.PostMovie(movieToCreate);

        await _unitOfWork.CompleteAsync();

        var movieDto = new MovieDto
        {
            Id = movie!.Id,
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Genre = genre.GenreName
        };

        return movieDto;
    }

    public async Task<MovieDetailsCreateDto> PostMovieDetails(int movieId, MovieDetailsCreateDto details)
    {
        if (!await _unitOfWork.Movies.AnyAsync(movieId))
            throw new BadRequestException($"Movie with id {movieId} was not found.");

        var movie = await _unitOfWork.Movies.GetMovie(movieId, true, false);

        if (movie!.Details is not null)
            throw new BadRequestException($"Movie with id {movieId} already has details.");

        var movieDetailsToCreate = new MovieDetails
        {
            Synopsis = details.Synopsis,
            Language = details.Language,
            Budget = details.Budget,
            MovieId = movieId
        };

        var movieDetails = await _unitOfWork.Movies.PostMovieDetails(movieId, movieDetailsToCreate);

        await _unitOfWork.CompleteAsync();

        return details;
    }

    public async Task<bool> PutMovie(int movieId, MovieUpdateDto movieDto)
    {
        if (movieId != movieDto.Id)
            throw new BadRequestException($"Movie ID of {movieId} does not match the ID of {movieDto.Id} in the request body.");

        if (!await _unitOfWork.Movies.AnyAsync(movieId))
            throw new NotFoundException($"Movie with id {movieId} was not found.");

        var movie = await _unitOfWork.Movies.GetMovie(movieId, false, false);

        if (movieDto.GenreId.HasValue) { 
            var genre = await _unitOfWork.Movies.GetGenre(movieDto.GenreId.Value);

            if (genre is null)
                throw new BadRequestException($"Genre with id {movieDto.GenreId.Value} does not exist.");
        }

        movie!.Title = movieDto.Title ?? movie.Title;
        movie.Year = movieDto.Year ?? movie.Year;
        movie.Duration = movieDto.Duration ?? movie.Duration;
        movie.GenreId = movieDto.GenreId ?? movie.GenreId;

        await _unitOfWork.CompleteAsync();

        return true;
    }

    public async Task<bool> PatchMovie(int movieId, MoviePatchDto movieDto)
    {
        if (movieId != movieDto.Id)
            throw new BadRequestException($"Movie ID of {movieId} does not match the ID of {movieDto.Id} in the request body.");

        if (!await _unitOfWork.Movies.AnyAsync(movieId))
            throw new NotFoundException($"Movie with id {movieId} was not found.");

        var movie = await _unitOfWork.Movies.GetMovie(movieId, true, false);

        var details = await _unitOfWork.Movies.GetMovieDetails(movieId);

        movie!.Title = movieDto.Title ?? movie.Title;
        movie.Year = movieDto.Year ?? movie.Year;
        movie.Duration = movieDto.Duration ?? movie.Duration;
        
        if (movie.Details is not null)
        {
            movie.Details.Synopsis = movieDto.Synopsis ?? movie.Details.Synopsis;
            movie.Details.Language = movieDto.Language ?? movie.Details.Language;
            movie.Details.Budget = movieDto.Budget ?? movie.Details.Budget;
        }

        await _unitOfWork.CompleteAsync();

        return true;
    }

    public async Task<bool> DeleteMovie(int movieId)
    {
        if (!await _unitOfWork.Movies.AnyAsync(movieId))
            throw new NotFoundException($"Movie with id {movieId} was not found.");

        await _unitOfWork.Movies.DeleteMovie(movieId);

        await _unitOfWork.CompleteAsync();

        return true;
    }

    public async Task<List<GenreDto>> GetGenres()
    {
        var genres = await _unitOfWork.Movies.GetGenres();
        return genres.Select(g => new GenreDto
        {
            GenreId = g.Id,
            GenreName = g.GenreName
        }).ToList();
    }
}
