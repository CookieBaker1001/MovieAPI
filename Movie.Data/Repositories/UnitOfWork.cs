using Movie.Core.DomainContracts;
using Movie.Data.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Data.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly MovieAPIContext _context;

    private readonly IMovieRepository _movieRepository;
    private readonly IReviewRepository _reviewRepository;
    private readonly IActorRepository _actorRepository;
    public UnitOfWork(MovieAPIContext context, 
        IMovieRepository movieRepository, 
        IReviewRepository reviewRepository, 
        IActorRepository actorRepository)
    {
        _context = context;
        _movieRepository = movieRepository;
        _reviewRepository = reviewRepository;
        _actorRepository = actorRepository;
    }
    public IMovieRepository Movies => _movieRepository;

    public IReviewRepository Reviews => _reviewRepository;

    public IActorRepository Actors => _actorRepository;

    public async Task CompleteAsync()
    {
        await _context.SaveChangesAsync();
    }
}
