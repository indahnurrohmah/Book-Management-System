using Microsoft.AspNetCore.Mvc;
using YtBookStore.Repositories.Abstract;
using YtBookStore.Models.Domain.Nuget;

namespace YtBookStore.ApiControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublisherApiController : ControllerBase
    {
        private readonly IPublisherService _service;

        public PublisherApiController(IPublisherService service) => _service = service;

        [HttpPost("add")]
        public IActionResult Add([FromBody] Publisher model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return HandleServiceCall(
                () => _service.Add(model),
                "Added Successfully",
                model
            );
        }

        [HttpPut("update/{id}")]
        public IActionResult Update(int id, [FromBody] Publisher model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var record = _service.FindById(id);
            if (record == null)
                return NotFound("Record not found.");

            model.Id = id; // Ensure the ID matches the route parameter
            return HandleServiceCall(
                () => _service.Update(model),
                "Updated Successfully",
                model
            );
        }

        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var result = _service.Delete(id);
            if (result)
                return Ok("Deleted Successfully");

            return StatusCode(500, "Error occurred on server side.");
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            var data = _service.GetAll();
            return Ok(data);
        }

        [HttpGet("get/{id}")]
        public IActionResult GetById(int id)
        {
            var record = _service.FindById(id);
            if (record == null)
                return NotFound("Record not found.");

            return Ok(record);
        }

        private IActionResult HandleServiceCall(Func<bool> serviceCall, string successMessage, Publisher model = null)
        {
            try
            {
                if (serviceCall())
                    return Ok(successMessage);

                return StatusCode(500, "Error occurred on server side.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}
