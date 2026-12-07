using System.ComponentModel.DataAnnotations;

namespace Movie.Core.Model;

public class MovieDetails
{
    public int Id { get; set; }
    [MaxLength(750)]
    public string Synopsis { get; set; } = string.Empty;
    [MinLength(2), MaxLength(25)]
    public string Language { get; set; } = string.Empty;
    [Range(0, int.MaxValue)]
    public int Budget { get; set; }
    [Required]
    public int MovieId { get; set; }
    public VideoMovie Movie { get; set; } = new VideoMovie();
}
