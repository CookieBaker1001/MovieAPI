using Movie.Core.DTO;
using Movie.Core.Model;

namespace Movie.Core.DomainContracts;

public interface IActorRepository
{
    Task<IEnumerable<Actor>> GetActors(string? name, int? birthYear);
    Task<Actor?> GetActor(int actorId, bool? withMovies);
    Task<bool> AnyAsync(int actorId);
    Task<bool> AddActorToMovie(int movieId, int actorId);
    Task<Actor> PostActor(ActorCreateDto actorDto);
    Task<bool> PutActor(int? actorId, ActorUpdateDto actorDto);
    Task<bool> DeleteActor(int? actorId);
}