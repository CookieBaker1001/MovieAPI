using Movie.Core.DTO;
using Movie.Core.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Core.Interface
{
    public interface IActorRepository
    {
        Task<IEnumerable<ActorDto>> GetActors(string? name, int? birthYear);
        Task<IActorDto?> GetActor(int actorId, bool? withMovies);
        Task<bool> AddActorToMovie(int movieId, int actorId);
        Task<Actor> PostActor(ActorCreateDto actorDto);
        Task<bool> PutActor(int? actorId, ActorUpdateDto actorDto);
        Task<bool> DeleteActor(int? actorId);
    }
}
