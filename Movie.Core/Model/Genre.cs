using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Core.Model
{
    public class Genre
    {
        public int Id { get; set; }
        public string GenreName { get; set; } = string.Empty;
        public int MovieDetailsId { get; set; }
        public ICollection<MovieDetails> MovieDetails { get; set; } = new List<MovieDetails>();
    }
}
