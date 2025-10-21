using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using YtBookStore.Models.Domain.Nuget;
using YtBookStore.Repositories.Abstract;

namespace YtBookStore.ApiControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenreApiController : ControllerBase
    {
        private readonly IGenreService _service;
        private readonly ILogger<GenreApiController> _logger;

        public GenreApiController(IGenreService service, ILogger<GenreApiController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var genres = _service.GetAll();
            return Ok(genres);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var genre = _service.FindById(id);
            if (genre == null)
                return NotFound(new { Message = "Genre not found" });

            return Ok(genre);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Genre model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                if (_service.Add(model))
                    return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while adding the genre.");
                return StatusCode(500, new { Message = "An error occurred on the server." });
            }

            return BadRequest(new { Message = "Failed to add genre." });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Genre model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != model.Id)
                return BadRequest(new { Message = "ID mismatch." });

            try
            {
                if (_service.Update(model))
                    return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating the genre.");
                return StatusCode(500, new { Message = "An error occurred on the server." });
            }

            return NotFound(new { Message = "Genre not found." });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                if (_service.Delete(id))
                    return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting the genre.");
                return StatusCode(500, new { Message = "An error occurred on the server." });
            }

            return NotFound(new { Message = "Genre not found." });
        }
    }
}
