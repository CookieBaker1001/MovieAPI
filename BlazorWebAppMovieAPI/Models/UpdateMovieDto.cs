namespace BlazorWebAppMovieAPI.Models;

public class UpdateMovieDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Duration { get; set; }
    public int GenreId { get; set; }
    public string? Synopsis { get; set; }
    public string? Language { get; set; }
    public int? Budget { get; set; }
}
