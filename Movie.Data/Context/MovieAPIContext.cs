using Microsoft.EntityFrameworkCore;
using Movie.Core.Model;

namespace Movie.Data.Context;

public class MovieAPIContext : DbContext
{

    public MovieAPIContext(DbContextOptions<MovieAPIContext> options) 
        : base(options)
    {
    }

    public DbSet<VideoMovie> Movies { get; set; } = default!;
    public DbSet<MovieDetails> MovieDetails { get; set; } = default!;
    public DbSet<Actor> Actors { get; set; } = default!;
    public DbSet<Review> Reviews { get; set; } = default!;
    public DbSet<Genre> Genres { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VideoMovie>()
            .ToTable("Movies")
            .HasKey(vm => vm.Id);
        modelBuilder.Entity<VideoMovie>()
            .Property(vm => vm.Title)
            .IsRequired();
        modelBuilder.Entity<VideoMovie>()
            .HasOne(vm => vm.Details)
            .WithOne(md => md.Movie)
            .HasForeignKey<MovieDetails>(md => md.MovieId);
        modelBuilder.Entity<VideoMovie>()
            .HasMany(vm => vm.Reviews)
            .WithOne(r => r.Movie)
            .HasForeignKey(r => r.MovieId)
            .IsRequired();
        modelBuilder.Entity<VideoMovie>()
            .HasMany(vm => vm.Actors)
            .WithMany(a => a.Movies);
        modelBuilder.Entity<VideoMovie>()
            .HasOne(vm => vm.Genre)
            .WithMany(g => g.Movies)
            .HasForeignKey(vm => vm.GenreId)
            .IsRequired();

        modelBuilder.Entity<MovieDetails>()
            .ToTable("MovieDetails")
            .HasKey(md => md.Id);

        modelBuilder.Entity<Genre>()
            .ToTable("Genres")
            .HasKey(g => g.Id);
        modelBuilder.Entity<Genre>()
            .Property(g => g.GenreName)
            .IsRequired();

        modelBuilder.Entity<Actor>()
            .ToTable("Actors")
            .HasKey(a => a.Id);
        modelBuilder.Entity<Actor>()
            .Property(a => a.Name)
            .IsRequired();

        modelBuilder.Entity<Review>()
            .ToTable("Reviews")
            .HasKey(r => r.Id);
        modelBuilder.Entity<Review>()
            .Property(r => r.ReviewerName)
            .IsRequired();

        base.OnModelCreating(modelBuilder);
    }
}
