using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Movie.Core.DTO;

public class MoviePatchDto
{
    public int Id { get; set; }
    public string? Title { get; set; }
    [Range(1800, 2026)]
    public int? Year { get; set; }
    [Range(0, int.MaxValue)]
    public int? Duration { get; set; }
    //public int? GenreId { get; set; }
    //public string? Genre { get; set; }
    public string? Synopsis { get; set; } = string.Empty;
    [MinLength(1), MaxLength(50)]
    public string? Language { get; set; } = string.Empty;
    [Range(0, int.MaxValue)]
    public int? Budget { get; set; }
}
