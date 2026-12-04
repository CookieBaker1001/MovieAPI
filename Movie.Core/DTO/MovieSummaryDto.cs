using Movie.Core.Model;

namespace Movie.Core.DTO;

public class MovieSummaryDto
{
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Duration { get; set; }

    public List<GenreDto> Genres { get; set; } = new List<GenreDto>();
    public string? Synopsis { get; set; } = string.Empty;
    public string? Language { get; set; } = string.Empty;
    public int? Budget { get; set; }

    public List<ReviewDto>? Reviews { get; set; }
    public List<ActorDto>? Actors { get; set; }
}
