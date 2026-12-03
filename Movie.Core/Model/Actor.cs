using System.ComponentModel.DataAnnotations;

namespace Movie.Core.Model;

public class Actor
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
    [Range(1800, 2026)]
    public int BirthYear { get; set; }
    public List<VideoMovie> Movies { get; set; } = new List<VideoMovie>();
}
