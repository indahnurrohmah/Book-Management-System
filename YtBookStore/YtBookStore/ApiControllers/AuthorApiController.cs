using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using YtBookStore.Models.Domain.Nuget;
using YtBookStore.Repositories.Abstract;

namespace YtBookStore.ApiControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorApiController : ControllerBase
    {
        private readonly IAuthorService _service;
        private readonly ILogger<AuthorApiController> _logger;

        public AuthorApiController(IAuthorService service, ILogger<AuthorApiController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var authors = _service.GetAll();
            return Ok(authors);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var author = _service.FindById(id);
            if (author == null)
                return NotFound(new { Message = "Author not found" });

            return Ok(author);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Author model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_service.Add(model))
                return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);

            return BadRequest(new { Message = "Failed to add author" });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Author model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != model.Id)
                return BadRequest(new { Message = "ID mismatch" });

            if (_service.Update(model))
                return NoContent();

            return NotFound(new { Message = "Author not found" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (_service.Delete(id))
                return NoContent();

            return NotFound(new { Message = "Author not found" });
        }
    }
}
