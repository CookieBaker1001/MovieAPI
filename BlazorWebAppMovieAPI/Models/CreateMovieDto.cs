using System.ComponentModel.DataAnnotations;

namespace BlazorWebAppMovieAPI.Models;

public class CreateMovieDto
{
    [Required]
    public string Title { get; set; } = string.Empty;
    [Range(1800, 2026)]
    public int Year { get; set; }
    [Range(0, int.MaxValue)]
    public int Duration { get; set; }
    public int GenreId { get; set; }
}
