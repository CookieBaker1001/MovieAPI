using Movie.Service.Contracts;
using Movie.Core.DomainContracts;
using Movie.Service.Contracts.Services;

namespace Movie.Services;

public class ServiceManager : IServiceManager
{
    private readonly IUnitOfWork _unitOfWork;

    public IMovieService MovieService { get; }
    public IActorService ActorService { get; }
    public IReviewService ReviewService { get; }

    public ServiceManager(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        MovieService = new MovieService(_unitOfWork);
        ActorService = new ActorService(_unitOfWork);
        ReviewService = new ReviewService(_unitOfWork);
    }
}
