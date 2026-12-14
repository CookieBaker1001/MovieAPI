using Movie.Service.Contracts.Services;

namespace Movie.Service.Contracts;

public interface IServiceManager
{
    IMovieService MovieService { get; }
    IReviewService ReviewService { get; }
    IActorService ActorService { get; }
}
