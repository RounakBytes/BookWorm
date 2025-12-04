using BookWorm.Core.Models;
using BookWorm.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace BookWorm.Controllers
{
    [Route("api/[controller]")]
    public class DataController : Controller
    {
        private readonly BookWormDbContext _context;

        public BadDbContextController(BookWormDbContext context)
        {
            _context = context;
        }

        [HttpGet("books")]
        public async Task<IActionResult> GetBooksDirectly()
        {
            var books = await _context.Books
                .Include(b => b.Category)
                .Where(b => b.Price > 10)
                .ToListAsync();

            return Ok(books);
        }

        [HttpPost("books")]
        public async Task<IActionResult> CreateBookDirectly([FromBody] Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return Ok(book);
        }

        [HttpDelete("books/{id}")]
        public async Task<IActionResult> DeleteBookDirectly(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategoriesDirectly()
        {
            var categories = await _context.Categories.ToListAsync();
            return Ok(categories);
        }
    }
}