using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTO;

namespace Movie.Services;

internal class ActorService : IActorService
{
    private readonly IUnitOfWork _unitOfWork;

    public ActorService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ActorDto>> GetActors(string? name, int? birthYear)
    {
        var actors = await _unitOfWork.Actors.GetActors(name, birthYear);
        return actors;
    }

    public async Task<IActorDto?> GetActor(int actorId, bool? withMovies)
    {
        var actor = await _unitOfWork.Actors.GetActor(actorId, withMovies);
        return actor;
    }

    public async Task<bool> AddActorToMovie(int movieId, int actorId)
    {
        var result = await _unitOfWork.Actors.AddActorToMovie(movieId, actorId);
        return result;
    }

    public Task<ActorDto> PostActor(ActorCreateDto actorDto)
    {
        var actor = _unitOfWork.Actors.PostActor(actorDto);
        return actor;
    }

    public async Task<bool> PutActor(int? actorId, ActorUpdateDto actorDto)
    {
        var result = await _unitOfWork.Actors.PutActor(actorId, actorDto);
        return result;
    }

    public async Task<bool> DeleteActor(int? actorId)
    {
        var result = await _unitOfWork.Actors.DeleteActor(actorId);
        return result;
    }
}
