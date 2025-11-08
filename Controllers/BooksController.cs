using Lesson17.DTOs;
using Lesson17.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lesson17.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _db;
        public BooksController(AppDbContext db) => _db = db;

        // GET /api/books - доступно всім
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _db.Books.ToListAsync();
            return Ok(books);
        }

        // POST /api/books - Admin only
        [HttpPost, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] BookDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var book = new Book
            {
                Title = dto.Title,
                Description = dto.Description,
                Author = dto.Author,
                Year = dto.Year
            };
            _db.Books.Add(book);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        // GET /api/books/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var b = await _db.Books.FindAsync(id);
            if (b == null) return NotFound();
            return Ok(b);
        }

        // PUT /api/books/{id} - Admin only
        [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] BookDto dto)
        {
            var book = await _db.Books.FindAsync(id);
            if (book == null) return NotFound();

            if (!ModelState.IsValid) return BadRequest(ModelState);

            book.Title = dto.Title;
            book.Description = dto.Description;
            book.Author = dto.Author;
            book.Year = dto.Year;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/books/{id} - Admin only
        [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book == null) return NotFound();
            _db.Books.Remove(book);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
