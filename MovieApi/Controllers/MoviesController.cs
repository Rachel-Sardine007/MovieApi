using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class MoviesController : Controller
    {
        // inject access to Db directly 
        private readonly MovieDbContext _context;
        public MoviesController(MovieDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            // Get all movies from the database
            var movies = await _context.Movies.ToListAsync();
            // Select data
            var result = movies.Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Description = m.Description,
                Director = new DirectorDto
                {
                    Name = m.Director.Name,
                    Nationality = m.Director.Nationality
                }
            });

            return Ok(movies);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovieById(int id) 
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) {
                return NotFound();
            }
            return Ok(movie);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMovieDto dto) {
            // CreateMovieDto - input object

            // Check if director exists
            var director = await _context.Directors.FirstOrDefaultAsync(
                d => d.Name == dto.Director.Name && d.Nationality == dto.Director.Nationality);
            // If not create a new 
            if (director == null)
            {
                director = new Director
                {
                    Name = dto.Director.Name,
                    Nationality = dto.Director.Nationality
                };
            }
            // save in Db
            _context.Directors.Add(director);

            var movie = new Movie
            {
                Title = dto.Title,
                Description = dto.Description,
                Director = director,
            };
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Movie updatedMovie)
        {
            var existing = await _context.Movies.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }
            existing.Title = updatedMovie.Title;
            existing.Description = updatedMovie.Description;
            existing.Director = updatedMovie.Director;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if(movie == null ) { return NotFound(); }

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return NoContent();
        }



    }
}
