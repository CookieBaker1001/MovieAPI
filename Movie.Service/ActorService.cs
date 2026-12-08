using Movie.Service.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTO;
using Movie.Core.Pagination;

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

    public async Task<ActorDto?> GetActor(int actorId, bool? withMovies)
    {
        var actor = await _unitOfWork.Actors.GetActor(actorId, withMovies);
        
        if (actor is null)
            return null;

        var actorDto = new ActorDto
        {
            Id = actor.Id,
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
        var result = await _unitOfWork.Actors.AddActorToMovie(movieId, actorId);
        if (result) await _unitOfWork.CompleteAsync();
        return result;
    }

    public async Task<ActorDto> PostActor(ActorCreateDto actorDto)
    {
        var actor = await _unitOfWork.Actors.PostActor(actorDto);

        await _unitOfWork.CompleteAsync();

        var actorToReturn = new ActorDto
        {
            Id = actor.Id,
            Name = actor.Name,
            BirthYear = actor.BirthYear
        };

        return actorToReturn;
    }

    public async Task<bool> PutActor(int? actorId, ActorUpdateDto actorDto)
    {
        var result = await _unitOfWork.Actors.PutActor(actorId, actorDto);
        if (result) await _unitOfWork.CompleteAsync();
        return result;
    }

    public async Task<bool> DeleteActor(int? actorId)
    {
        var result = await _unitOfWork.Actors.DeleteActor(actorId);
        if (result) await _unitOfWork.CompleteAsync();
        return result;
    }
}
