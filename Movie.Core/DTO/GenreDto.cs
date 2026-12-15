using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Core.DTO;

public class GenreDto
{
    public int GenreId { get; set; }
    public string GenreName { get; set; } = string.Empty;
}
