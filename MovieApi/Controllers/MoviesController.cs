using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.Models;

namespace MovieApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class MoviesController : Controller
    {

        private readonly MovieDbContext _context;
        public MoviesController(MovieDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var movie = await _context.movies.ToListAsync();
            return Ok(movie);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovieById(int id) 
        {
            var movie = await _context.movies.FindAsync(id);
            if (movie == null) {
                return NotFound();
            }
            return Ok(movie);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Movie newMovie) {
            _context.movies.Add(newMovie);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMovieById), new { id = newMovie.Id }, newMovie);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Movie updatedMovie)
        {
            var existing = await _context.movies.FindAsync(id);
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
            var movie = await _context.movies.FindAsync(id);
            if(movie == null ) { return NotFound(); }

            _context.movies.Remove(movie);
            await _context.SaveChangesAsync();
            return NoContent();
        }



    }
}
