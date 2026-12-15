namespace BlazorWebAppMovieAPI.Models;

public class MovieDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public int GenreId { get; set; }
    public string Genre { get; set; } = string.Empty;
    public int Duration { get; set; }
}
