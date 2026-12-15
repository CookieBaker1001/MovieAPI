namespace BlazorWebAppMovieAPI.Models;

public class ReviewDto
{
    public string ReviewerName { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public int Rating { get; set; }
}
