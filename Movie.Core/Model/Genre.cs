using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Movie.Core.Model;

public class Genre
{
    [Required]
    public int Id { get; set; }
    [Required]
    [MinLength(2)]
    [MaxLength(50)]
    public string GenreName { get; set; } = string.Empty;
    public ICollection<VideoMovie> Movies { get; set; } = new List<VideoMovie>();
}
