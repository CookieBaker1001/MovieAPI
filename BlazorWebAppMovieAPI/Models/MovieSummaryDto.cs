namespace BlazorWebAppMovieAPI.Models;

public class MovieSummaryDto
{
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Duration { get; set; }
    public string Genre { get; set; } = string.Empty;
    public string? Synopsis { get; set; }
    public string? Language { get; set; }
    public int? Budget { get; set; }
    public List<ReviewDto> Reviews { get; set; } = new();
    public List<ActorDto> Actors { get; set; } = new();
}
