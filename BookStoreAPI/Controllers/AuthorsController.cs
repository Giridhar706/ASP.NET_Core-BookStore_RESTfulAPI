using Microsoft.AspNetCore.Mvc;
using BookStoreAPI.Data;
using BookStoreAPI.Models;

namespace BookStoreAPI.Controllers
{
    [ApiController]
    [Route("api/authors")]
    public class AuthorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthorsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Author>> GetAuthors()
        {
            return Ok(_context.Authors);
        }

        [HttpGet("{id}")]
        public ActionResult<Author> GetAuthorById(int id)
        {
            var author = _context.Authors.FirstOrDefault(a => a.Id == id);

            if (author == null)
            {
                return NotFound(new { message = "Author not found" });
            }

            return Ok(author);
        }

        [HttpPost]
        public ActionResult<Author> CreateAuthor(Author author)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            author.Id = _context.Authors.Max(a => a.Id) + 1;

            _context.Authors.Add(author);

            return CreatedAtAction(nameof(GetAuthorById), new { id = author.Id }, author);
        }

        [HttpGet("{authorId}/books")]
        public ActionResult<IEnumerable<Book>> GetBooksByAuthor(int authorId)
        {
            var authorExists = _context.Authors.Any(a => a.Id == authorId);

            if (!authorExists)
            {
                return NotFound(new { message = "Author not found" });
            }

            var books = _context.Books.Where(b => b.AuthorId == authorId).ToList();

            return Ok(books);
        }
    }
}