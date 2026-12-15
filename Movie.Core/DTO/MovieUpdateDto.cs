using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTO;

public class MovieUpdateDto
{
    public int Id { get; set; }
    public string? Title { get; set; }
    [Range(1800, 2026)]
    public int? Year { get; set; }
    [Range(0, int.MaxValue)]
    public int? Duration { get; set; }
    public int? GenreId { get; set; }
}
