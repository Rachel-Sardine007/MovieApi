using MovieApi.Models;
using System.ComponentModel.DataAnnotations;

namespace MovieApi.DTOs
{
    public class MovieDto
    {
        // selective data presentation 
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public DirectorDto Director { get; set; }
        
        public string Description { get; set; }
    }
}
