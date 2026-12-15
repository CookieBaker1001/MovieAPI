using Movie.Core.DTO;
using Movie.Core.Pagination;

namespace Movie.Service.Contracts.Services;

public interface IActorService
{
    Task<PagedResult<ActorDto>> GetActors(string? name, int? birthYear, int pageSize, int page);
    Task<ActorDto> GetActor(int actorId, bool? withMovies);
    Task<bool> AddActorToMovie(int movieId, int actorId);
    Task<ActorDto> PostActor(ActorCreateDto actorDto);
    Task<bool> PutActor(int actorId, ActorUpdateDto actorDto);
    Task<bool> DeleteActor(int actorId);
}
