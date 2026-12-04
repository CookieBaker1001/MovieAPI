using Movie.Core.Model;

namespace Movie.Core.DTO;

public class MovieDetailDto
{
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Duration { get; set; }

    public List<Genre> Genres { get; set; } = new List<Genre>();
    public string? Synopsis { get; set; } = string.Empty;
    public string? Language { get; set; } = string.Empty;
    public int? Budget { get; set; }

    public List<ReviewDto>? Reviews { get; set; }
    public List<ActorDto>? Actors { get; set; }
}
