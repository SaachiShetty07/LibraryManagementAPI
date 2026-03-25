// Controllers/BooksController.cs
using LibraryManagementSystem.API.Data;
using LibraryManagementSystem.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryManagementSystem.API.Controllers
{
  [Route("api/[controller]")] // Defines the base route for this controller (e.g., /api/Books)
  [ApiController] // Indicates that this class is an API controller
  public class BooksController : ControllerBase
  {
    private readonly LibraryContext _context;

    public BooksController(LibraryContext context)
    {
      _context = context;
    }

    // GET: api/Books
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
    {
      return await _context.Books.ToListAsync();
    }

    // GET: api/Books/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Book>> GetBook(int id)
    {
      var book = await _context.Books.FindAsync(id);

      if (book == null)
      {
        return NotFound(); // Returns a 404 Not Found if the book doesn't exist
      }

      return book;
    }

    // POST: api/Books
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Book>> PostBook(Book book)
    {
      _context.Books.Add(book);
      await _context.SaveChangesAsync();

      // Returns a 201 Created status code with the newly created book and a link to it
      return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
    }

    // PUT: api/Books/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutBook(int id, Book book)
    {
      if (id != book.Id)
      {
        return BadRequest(); // Returns a 400 Bad Request if the ID in the URL doesn't match the book ID
      }

      _context.Entry(book).State = EntityState.Modified;

      try
      {
        await _context.SaveChangesAsync();
      }
      catch (DbUpdateConcurrencyException)
      {
        if (!BookExists(id))
        {
          return NotFound(); // Returns 404 if the book was deleted by another process
        }
        else
        {
          throw; // Re-throw other concurrency exceptions
        }
      }

      return NoContent(); // Returns a 204 No Content status code for a successful update
    }

    // DELETE: api/Books/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
      var book = await _context.Books.FindAsync(id);
      if (book == null)
      {
        return NotFound(); // Returns 404 if the book doesn't exist
      }

      _context.Books.Remove(book);
      await _context.SaveChangesAsync();

      return NoContent(); // Returns 204 No Content for a successful deletion
    }

    private bool BookExists(int id)
    {
      return _context.Books.Any(e => e.Id == id);
    }
  }
}