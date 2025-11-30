using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myFirstAPI.Data;
using myFirstAPI.Models;
using static System.Reflection.Metadata.BlobBuilder;

namespace myFirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksdbController : ControllerBase
    {

        private readonly FirstAPIContext _context;

        public BooksdbController(FirstAPIContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> getBooks()
        {
            return Ok(await _context.Books.ToListAsync());

        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> getBookById(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books.FirstOrDefaultAsync(x => x.ID == id);

            return Ok(book);
            
        }

        [HttpPost]
        public async Task<ActionResult> AddBook(Book newBook)
        {
            if (newBook == null)
                return BadRequest();

            await _context.Books.AddAsync(newBook);
            await _context.SaveChangesAsync();

            return Created();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, Book updatedBook)
        {
            if (id == null)
                return NotFound();

            var oldBook = await _context.Books.FirstOrDefaultAsync(x => x.ID == id);

            if (oldBook == null)
                return NotFound();

            oldBook.ID = updatedBook.ID;
            oldBook.Title = updatedBook.Title;
            oldBook.Author = updatedBook.Author;
            oldBook.YearPublished = updatedBook.YearPublished;

            _context.Books.Add(oldBook);
            await _context.SaveChangesAsync();

            return Ok(oldBook);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            if (id == null)
                return NotFound();

            var book = await _context.Books.FirstOrDefaultAsync(x => x.ID == id);

            if (book == null)
                return NotFound();

              _context.Books.RemoveRange(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}


