using Movie.Core.Model;
using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTO;

public class MovieDetailsCreateDto
{
    [MinLength(1), MaxLength(1000)]
    public string Synopsis { get; set; } = string.Empty;
    [MinLength(1), MaxLength(50)]
    public string Language { get; set; } = string.Empty;
    [Range(0, int.MaxValue)]
    public int Budget { get; set; }
}
