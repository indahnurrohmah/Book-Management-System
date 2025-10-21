using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using YtBookStore.Models.Domain;
using YtBookStore.Repositories.Abstract;

namespace YtBookStore.ApiControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookApiController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly IAuthorService _authorService;
        private readonly IGenreService _genreService;
        private readonly IPublisherService _publisherService;
        private readonly ILogger<BookApiController> _logger;

        public BookApiController(
            IBookService bookService,
            IGenreService genreService,
            IPublisherService publisherService,
            IAuthorService authorService,
            ILogger<BookApiController> logger)
        {
            _bookService = bookService;
            _genreService = genreService;
            _publisherService = publisherService;
            _authorService = authorService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var books = _bookService.GetAll();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var book = _bookService.FindById(id);
            if (book == null)
                return NotFound(new { Message = "Book not found" });

            return Ok(book);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Book model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_bookService.Add(model))
                return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);

            return BadRequest(new { Message = "Failed to add book" });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Book model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != model.Id)
                return BadRequest(new { Message = "ID mismatch" });

            if (_bookService.Update(model))
                return NoContent();

            return NotFound(new { Message = "Book not found" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (_bookService.Delete(id))
                return NoContent();

            return NotFound(new { Message = "Book not found" });
        }

        [HttpGet("metadata")]
        public IActionResult GetMetadata()
        {
            var authors = _authorService.GetAll();
            var genres = _genreService.GetAll();
            var publishers = _publisherService.GetAll();

            return Ok(new
            {
                Authors = authors.Select(a => new { a.Id, a.AuthorName }),
                Genres = genres.Select(g => new { g.Id, g.Name }),
                Publishers = publishers.Select(p => new { p.Id, p.PublisherName })
            });
        }
    }
}
