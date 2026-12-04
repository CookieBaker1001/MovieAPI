using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Core.DTO;

public class GenreDto
{
    public int Id { get; set; }
    public string GenreName { get; set; } = string.Empty;
}
