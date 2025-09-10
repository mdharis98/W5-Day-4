using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly JsonStorage _storage;

        public BooksController()
        {
            _storage = new JsonStorage();
        }

        [HttpGet]
        public IActionResult GetBooks() => Ok(_storage.Books);

        [HttpPost]
        public IActionResult AddBook(Book book)
        {
            _storage.AddBook(book);
            return Ok(book);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, Book book)
        {
            if (id != book.BookId) return BadRequest();
            _storage.UpdateBook(book);
            return Ok(book);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            _storage.DeleteBook(id);
            return Ok();
        }
    }
}
