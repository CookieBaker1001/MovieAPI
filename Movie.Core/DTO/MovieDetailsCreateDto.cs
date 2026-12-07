using Movie.Core.Model;

namespace Movie.Core.DTO;

public class MovieDetailsCreateDto
{
    public string Synopsis { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public int Budget { get; set; }
}
