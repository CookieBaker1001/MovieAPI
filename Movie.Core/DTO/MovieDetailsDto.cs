using Movie.Core.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Movie.Core.DTO;

public class MovieDetailsDto
{
    public List<GenreDto> Genres { get; set; } = new List<GenreDto>();
    public string Synopsis { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public int Budget { get; set; }
}
