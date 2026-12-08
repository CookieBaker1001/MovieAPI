using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Core.Model;

public class Genre
{
    public int Id { get; set; }
    public string GenreName { get; set; } = string.Empty;
    public ICollection<VideoMovie> Movies { get; set; } = new List<VideoMovie>();
}
