using Movie.Core.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Movie.Core.DTO;

public class MovieDetailsDto
{
    public GenreDto Genre { get; set; } = new GenreDto();
    public string Synopsis { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public int Budget { get; set; }
}
