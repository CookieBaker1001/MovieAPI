using Movie.Core.DomainContracts;
using Movie.Core.DTO;
using Movie.Core.Exceptions;
using Movie.Core.Model;
using Movie.Core.Pagination;
using Movie.Service.Contracts.Services;

namespace Movie.Services;

internal class ActorService : IActorService
{
    private readonly IUnitOfWork _unitOfWork;

    public ActorService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<ActorDto>> GetActors(string? name, int? birthYear, 
        int pageSize, int page)
    {
        var actors = await _unitOfWork.Actors.GetActors(name, birthYear, Math.Clamp(pageSize, 1, 100), page);

        var pagedResult = new PagedResult<ActorDto>
        {
            Meta = actors.Meta,
            Data = actors.Data.Select(a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            }).ToList()
        };

        return pagedResult;
    }

    public async Task<ActorDto> GetActor(int actorId, bool? withMovies)
    {
        if (!await _unitOfWork.Actors.AnyAsync(actorId))
            throw new NotFoundException($"Actor with id {actorId} was not found.");

        var actor = await _unitOfWork.Actors.GetActor(actorId, withMovies);

        var actorDto = new ActorDto
        {
            Id = actor!.Id,
            Name = actor.Name,
            BirthYear = actor.BirthYear,
            Movies = new List<MovieDto>()
        };
        if (withMovies is true) {
            actorDto.Movies = actor.Movies?.Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Duration = m.Duration
            }).ToList() ?? new List<MovieDto>();
        }

        return actorDto;
    }

    public async Task<bool> AddActorToMovie(int movieId, int actorId)
    {
        if (!await _unitOfWork.Movies.AnyAsync(movieId))
            throw new NotFoundException($"Movie with id {movieId} was not found.");
        if (!await _unitOfWork.Actors.AnyAsync(actorId))
            throw new NotFoundException($"Actor with id {actorId} was not found.");

        await _unitOfWork.Actors.AddActorToMovie(movieId, actorId);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<ActorDto> PostActor(ActorCreateDto actorDto)
    {
        var actor = new Actor
        {
            Name = actorDto.Name,
            BirthYear = actorDto.BirthYear
        };

        var actorResult = await _unitOfWork.Actors.PostActor(actor);

        await _unitOfWork.CompleteAsync();

        var actorToReturn = new ActorDto
        {
            Id = actorResult.Id,
            Name = actorResult.Name,
            BirthYear = actorResult.BirthYear
        };

        return actorToReturn;
    }

    public async Task<bool> PutActor(int actorId, ActorUpdateDto actorDto)
    {
        if (!await _unitOfWork.Actors.AnyAsync(actorId))
            throw new NotFoundException($"Actor with id {actorId} was not found.");

        var actor = new Actor
        {
            Id = actorDto.Id,
            Name = actorDto.Name,
            BirthYear = actorDto.BirthYear
        };

        await _unitOfWork.Actors.PutActor(actorId, actor);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> DeleteActor(int actorId)
    {
        if (!await _unitOfWork.Actors.AnyAsync(actorId))
            throw new NotFoundException($"Actor with id {actorId} was not found.");

        await _unitOfWork.Actors.DeleteActor(actorId);
        await _unitOfWork.CompleteAsync();
        return true;
    }
}
