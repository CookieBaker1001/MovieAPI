using Movie.Core.DTO;

namespace Movie.Contracts;

public interface IActorService
{
    Task<IEnumerable<ActorDto>> GetActors(string? name, int? birthYear);
    Task<IActorDto?> GetActor(int actorId, bool? withMovies);
    Task<bool> AddActorToMovie(int movieId, int actorId);
    Task<ActorDto> PostActor(ActorCreateDto actorDto);
    Task<bool> PutActor(int? actorId, ActorUpdateDto actorDto);
    Task<bool> DeleteActor(int? actorId);
}
